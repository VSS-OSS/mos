using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisExpMest.Sale.Create;
using MOS.MANAGER.HisServiceReq;
using MOS.MANAGER.HisServiceReqMaty;
using MOS.MANAGER.HisServiceReqMety;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisTransReq.CreateByOutStockPres
{
    /// <summary>
    /// Sau khi ngan hang bao thanh toan thanh cong cho yeu cau thanh toan loai
    /// "theo don thuoc mua ngoai": lap phieu xuat ban tai nha thuoc cua don,
    /// ghi bien lai theo cau hinh ma QR, va de phieu o trang thai da duyet.
    /// Viec thuc xuat do nha thuoc bam tay.
    /// </summary>
    class OutStockPresExpMestProcessor : BusinessBase
    {
        private HisExpMestSaleCreate hisExpMestSaleCreate;

        internal OutStockPresExpMestProcessor(CommonParam param)
            : base(param)
        {
            this.hisExpMestSaleCreate = new HisExpMestSaleCreate(param);
        }

        internal bool Run(HIS_TRANS_REQ transReq, string bankTransactionCode, string bankTransactionTime)
        {
            try
            {
                HIS_SERVICE_REQ serviceReq = this.GetServiceReq(transReq);
                if (serviceReq == null)
                {
                    throw new Exception("Khong tim thay don thuoc cua yeu cau thanh toan. TRANS_REQ_ID: " + transReq.ID);
                }

                if (this.HasSaleExpMest(serviceReq.ID))
                {
                    throw new Exception("Don thuoc da co phieu xuat ban. SERVICE_REQ_ID: " + serviceReq.ID);
                }

                V_HIS_MEDI_STOCK drugStore = this.GetDrugStore(serviceReq);
                if (drugStore == null)
                {
                    throw new Exception("Khong xac dinh duoc nha thuoc cua don. EXECUTE_ROOM_ID: " + serviceReq.EXECUTE_ROOM_ID);
                }

                List<ExpMedicineTypeSDO> medicines = null;
                List<ExpMaterialTypeSDO> materials = null;
                this.BuildItems(serviceReq.ID, ref medicines, ref materials);

                if (!IsNotNullOrEmpty(medicines) && !IsNotNullOrEmpty(materials))
                {
                    throw new Exception("Don thuoc khong con hang mua ngoai. SERVICE_REQ_ID: " + serviceReq.ID);
                }

                HisExpMestSaleSDO data = this.MakeSaleSdo(transReq, serviceReq, drugStore, medicines, materials);

                HisExpMestResultSDO resultData = null;
                if (!this.hisExpMestSaleCreate.Create(data, ref resultData))
                {
                    throw new Exception("Lap phieu xuat ban tu thanh toan ma QR that bai.");
                }

                this.ProcessTransactionInfo(resultData, transReq, bankTransactionCode, bankTransactionTime);

                this.WarnIfAutoExported(resultData);

                return true;
            }
            catch (Exception ex)
            {
                param.HasException = true;
                Inventec.Common.Logging.LogSystem.Error(ex);
                return false;
            }
        }

        /// <summary>
        /// Don thuoc gan voi yeu cau thanh toan qua cot lien ket san co tren y lenh.
        /// </summary>
        private HIS_SERVICE_REQ GetServiceReq(HIS_TRANS_REQ transReq)
        {
            string sql = "SELECT * FROM HIS_SERVICE_REQ WHERE TRANS_REQ_ID = :param1 AND NVL(IS_DELETE, 0) = 0";
            List<HIS_SERVICE_REQ> raws = DAOWorker.SqlDAO.GetSql<HIS_SERVICE_REQ>(sql, transReq.ID);
            return IsNotNullOrEmpty(raws) ? raws.FirstOrDefault() : null;
        }

        /// <summary>
        /// Chong lap phieu khi ngan hang goi lai nhieu lan.
        /// </summary>
        private bool HasSaleExpMest(long serviceReqId)
        {
            string sql = "SELECT COUNT(1) AS ID FROM HIS_EXP_MEST WHERE PRESCRIPTION_ID = :param1 AND EXP_MEST_TYPE_ID = :param2 AND NVL(IS_DELETE, 0) = 0";
            List<CountResult> counts = DAOWorker.SqlDAO.GetSql<CountResult>(sql, serviceReqId, IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__BAN);
            return IsNotNullOrEmpty(counts) && counts.FirstOrDefault().ID > 0;
        }

        /// <summary>
        /// Nha thuoc cua don lay theo phong xu ly cua y lenh - dung cach he thong dang gan khi ke don.
        /// </summary>
        private V_HIS_MEDI_STOCK GetDrugStore(HIS_SERVICE_REQ serviceReq)
        {
            return HisMediStockCFG.DATA.FirstOrDefault(o => o.ROOM_ID == serviceReq.EXECUTE_ROOM_ID
                && o.IS_ACTIVE == Constant.IS_TRUE
                && o.IS_DRUG_STORE == Constant.IS_TRUE
                && o.IS_BUSINESS == Constant.IS_TRUE);
        }

        private void BuildItems(long serviceReqId, ref List<ExpMedicineTypeSDO> medicines, ref List<ExpMaterialTypeSDO> materials)
        {
            long patientTypeId = HisServiceReqCFG.DEFAULT_DRUG_STORE_PATIENT_TYPE_ID;

            List<HIS_SERVICE_REQ_METY> meties = new HisServiceReqMetyGet().GetByServiceReqId(serviceReqId);
            if (IsNotNullOrEmpty(meties))
            {
                medicines = meties
                    .Where(o => o.MEDICINE_TYPE_ID.HasValue
                        && HisMedicineTypeCFG.DATA.Exists(t => t.ID == o.MEDICINE_TYPE_ID.Value && t.IS_OUT_HOSPITAL != Constant.IS_TRUE))
                    .Select(o => new ExpMedicineTypeSDO
                    {
                        MedicineTypeId = o.MEDICINE_TYPE_ID.Value,
                        Amount = o.AMOUNT,
                        PatientTypeId = patientTypeId,
                        //Truyen gia ke don xuong de bien lai ghi dung so tien benh nhan da tra qua ma QR
                        Price = o.PRICE,
                        VatRatio = OutStockPresPriceUtil.GetVatRatio(
                            HisMedicineTypeCFG.DATAVIEW.FirstOrDefault(t => t.ID == o.MEDICINE_TYPE_ID.Value)),
                        NumOrder = o.NUM_ORDER,
                        PresAmount = o.PRES_AMOUNT,
                        Tutorial = o.TUTORIAL,
                        Morning = o.MORNING,
                        Noon = o.NOON,
                        Afternoon = o.AFTERNOON,
                        Evening = o.EVENING,
                        HtuId = o.HTU_ID,
                        UseTimeTo = o.USE_TIME_TO
                    }).ToList();
            }

            List<HIS_SERVICE_REQ_MATY> maties = new HisServiceReqMatyGet().GetByServiceReqId(serviceReqId);
            if (IsNotNullOrEmpty(maties))
            {
                materials = maties
                    .Where(o => o.MATERIAL_TYPE_ID.HasValue
                        && HisMaterialTypeCFG.DATA.Exists(t => t.ID == o.MATERIAL_TYPE_ID.Value && t.IS_OUT_HOSPITAL != Constant.IS_TRUE))
                    .Select(o => new ExpMaterialTypeSDO
                    {
                        MaterialTypeId = o.MATERIAL_TYPE_ID.Value,
                        Amount = o.AMOUNT,
                        PatientTypeId = patientTypeId,
                        //Truyen gia ke don xuong de bien lai ghi dung so tien benh nhan da tra qua ma QR
                        Price = o.PRICE,
                        VatRatio = OutStockPresPriceUtil.GetVatRatio(
                            HisMaterialTypeCFG.DATAVIEW.FirstOrDefault(t => t.ID == o.MATERIAL_TYPE_ID.Value)),
                        NumOrder = o.NUM_ORDER
                    }).ToList();
            }
        }

        private HisExpMestSaleSDO MakeSaleSdo(HIS_TRANS_REQ transReq, HIS_SERVICE_REQ serviceReq, V_HIS_MEDI_STOCK drugStore,
            List<ExpMedicineTypeSDO> medicines, List<ExpMaterialTypeSDO> materials)
        {
            HisExpMestSaleSDO data = new HisExpMestSaleSDO();
            data.MediStockId = drugStore.ID;
            data.PatientTypeId = HisServiceReqCFG.DEFAULT_DRUG_STORE_PATIENT_TYPE_ID;
            data.PrescriptionId = serviceReq.ID;
            data.ReqRoomId = transReq.REQUEST_ROOM_ID ?? serviceReq.REQUEST_ROOM_ID;
            data.InstructionTime = serviceReq.INTRUCTION_TIME;
            data.PrescriptionReqLoginname = serviceReq.REQUEST_LOGINNAME;
            data.PrescriptionReqUsername = serviceReq.REQUEST_USERNAME;
            data.Medicines = medicines;
            data.Materials = materials;

            //Bien lai dung cau hinh thanh toan ma QR san co, hinh thuc thanh toan co dinh la QR
            data.CreateBill = true;
            data.PayFormId = IMSys.DbConfig.HIS_RS.HIS_PAY_FORM.ID__QR;
            if (HisTransReqCFG.QRPAYMENT_BILL_INFO != null && HisTransReqCFG.QRPAYMENT_BILL_INFO.AccountBook != null)
            {
                data.AccountBookId = HisTransReqCFG.QRPAYMENT_BILL_INFO.AccountBook.ID;
            }
            if (HisTransReqCFG.QRPAYMENT_BILL_INFO != null && HisTransReqCFG.QRPAYMENT_BILL_INFO.CashierRoom != null)
            {
                data.CashierRoomId = HisTransReqCFG.QRPAYMENT_BILL_INFO.CashierRoom.ID;
            }

            return data;
        }

        /// <summary>
        /// Gan thong tin giao dich ngan hang vao bien lai de doi soat ve sau.
        /// </summary>
        private void ProcessTransactionInfo(HisExpMestResultSDO resultData, HIS_TRANS_REQ transReq, string bankTransactionCode, string bankTransactionTime)
        {
            if (resultData == null || resultData.ExpMest == null || !resultData.ExpMest.BILL_ID.HasValue)
            {
                Inventec.Common.Logging.LogSystem.Warn("Phieu xuat ban khong co bien lai. Bo qua buoc gan thong tin giao dich ngan hang.");
                return;
            }

            string sql = "UPDATE HIS_TRANSACTION SET TRANS_REQ_ID = :param1, BANK_TRANSACTION_CODE = :param2, BANK_TRANSACTION_TIME = :param3 WHERE ID = :param4";
            if (!DAOWorker.SqlDAO.Execute(sql, transReq.ID, bankTransactionCode,
                    Inventec.Common.TypeConvert.Parse.ToInt64(bankTransactionTime), resultData.ExpMest.BILL_ID.Value))
            {
                throw new Exception("Cap nhat thong tin giao dich ngan hang cho bien lai that bai.");
            }
        }

        /// <summary>
        /// Kho khai bao tu dong thuc xuat se lam phieu xuat luon, trai voi yeu cau nha thuoc bam tay.
        /// Chi ghi canh bao de noi trien khai phat hien cau hinh sai.
        /// </summary>
        private void WarnIfAutoExported(HisExpMestResultSDO resultData)
        {
            if (resultData != null && resultData.ExpMest != null
                && resultData.ExpMest.EXP_MEST_STT_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__DONE)
            {
                Inventec.Common.Logging.LogSystem.Warn(
                    "Phieu xuat ban da tu dong thuc xuat ngay khi tao. Kiem tra cau hinh tu dong thuc xuat cua kho nha thuoc. EXP_MEST_CODE: "
                    + resultData.ExpMest.EXP_MEST_CODE);
            }
        }

        internal void Rollback()
        {
            try
            {
                this.hisExpMestSaleCreate.RollBack();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private class CountResult
        {
            public long ID { get; set; }
        }
    }
}
