using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisBillGoods;
using MOS.MANAGER.HisExpMest.Common.Approve;
using MOS.MANAGER.HisExpMest.Common.Export;
using MOS.MANAGER.HisExpMest.Common.Update;
using MOS.MANAGER.HisExpMestMaterial;
using MOS.MANAGER.HisExpMestMedicine;
using MOS.MANAGER.HisTransaction;
using MOS.MANAGER.HisTransactionExp;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisTransReq.CreateByOutStockPres
{
    /// <summary>
    /// Ngan hang bao thanh toan thanh cong cho yeu cau loai "theo don thuoc mua ngoai":
    /// DUYET phieu xuat ban co san cua don, roi GHI BIEN LAI.
    ///
    /// KHONG lap phieu moi. Phieu xuat ban da duoc he thong tao san luc ke don theo cau hinh
    /// MOS.HIS_SERVICE_REQ.IS_AUTO_CREATE_SALE_EXP_MEST, dang o trang thai yeu cau.
    /// Viec thuc xuat van do nha thuoc bam tay tai man Danh sach xuat.
    ///
    /// VI SAO KHONG GOI NGHIEP VU LAP PHIEU (HisExpMestSaleCreate) HAY THU TIEN TAI QUAY
    /// (PharmacyCashierPay): ca hai deu doi nguoi dung dang dang nhap va dang mo dung kho xuat
    /// (TokenManager.GetWorkPlace). Cua ngo ngan hang goi vao la AllowAnonymous - khong co phien
    /// dang nhap - nen dieu kien do khong bao gio thoa, tra ve loi
    /// "Ban dang khong truy cap vao kho xuat".
    /// Rieng nghiep vu duyet phieu co san tham so isAuto de bo qua kiem tra do; voi phieu loai
    /// xuat ban, isAuto KHONG doi bat ky hanh vi nao khac (da doi chieu tung noi su dung).
    ///
    /// THU TU: duyet truoc, bien lai sau. Duyet la luc he thong giu hang trong kho; neu kho
    /// khong con du hang thi buoc nay truot va CHUA co bien lai nao duoc sinh ra.
    /// Lam nguoc lai se de lai bien lai mo coi cho mot phieu chua duyet.
    /// </summary>
    class OutStockPresSettleProcessor : BusinessBase
    {
        private HisExpMestApprove hisExpMestApprove;
        private HisTransactionCreate hisTransactionCreate;
        private HisTransactionExpCreate hisTransactionExpCreate;
        private HisBillGoodsCreate hisBillGoodsCreate;
        private HisExpMestUpdate hisExpMestUpdate;

        internal OutStockPresSettleProcessor(CommonParam param)
            : base(param)
        {
            this.hisExpMestApprove = new HisExpMestApprove(param);
            this.hisTransactionCreate = new HisTransactionCreate(param);
            this.hisTransactionExpCreate = new HisTransactionExpCreate(param);
            this.hisBillGoodsCreate = new HisBillGoodsCreate(param);
            this.hisExpMestUpdate = new HisExpMestUpdate(param);
        }

        internal bool Run(HIS_TRANS_REQ transReq, V_HIS_ROOM requestRoom, V_HIS_TREATMENT_FEE_1 treatmentFee,
            string bankTransactionCode, string bankTransactionTime)
        {
            try
            {
                HIS_EXP_MEST saleExpMest = this.GetSaleExpMest(transReq);
                if (saleExpMest == null)
                {
                    throw new Exception("Khong tim thay phieu xuat ban dang cho duyet cua don thuoc. TRANS_REQ_ID: " + transReq.ID);
                }

                //Duyet phieu truoc - buoc duy nhat co the truot vi thieu hang
                HisExpMestResultSDO approveResult = null;
                if (!this.Approve(saleExpMest, ref approveResult))
                {
                    throw new Exception("Duyet phieu xuat ban that bai. EXP_MEST_ID: " + saleExpMest.ID);
                }

                //Nghiep vu duyet lam viec tren ban doc cua rieng no. Phai lay lai ban da duyet,
                //neu khong buoc ghi so bien lai ben duoi (cap nhat ca dong) se ghi de trang thai
                //ve lai "yeu cau", phieu coi nhu chua duyet.
                if (approveResult != null && approveResult.ExpMest != null)
                {
                    saleExpMest = approveResult.ExpMest;
                }
                else
                {
                    saleExpMest = this.GetSaleExpMestById(saleExpMest.ID);
                    if (saleExpMest == null)
                    {
                        throw new Exception("Khong doc lai duoc phieu xuat ban sau khi duyet.");
                    }
                }

                HIS_TRANSACTION bill = null;
                this.CreateBill(transReq, requestRoom, treatmentFee, saleExpMest, bankTransactionCode, bankTransactionTime, ref bill);

                this.CreateTransactionExp(saleExpMest, bill);
                this.CreateBillGoods(bill, approveResult);
                this.UpdateExpMestBill(saleExpMest, bill);

                this.AutoExportIfConfigured(saleExpMest);

                Inventec.Common.Logging.LogSystem.Info(String.Format(
                    "Da duyet phieu xuat ban va ghi bien lai cho don thuoc mua ngoai. EXP_MEST_CODE: {0}, TRANS_REQ_CODE: {1}, AMOUNT: {2}",
                    saleExpMest.EXP_MEST_CODE, transReq.TRANS_REQ_CODE, transReq.AMOUNT));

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
        /// Phieu xuat ban cua don thuoc gan voi yeu cau thanh toan.
        /// Chi lay phieu dang o trang thai yeu cau - phieu da duyet hoac da xuat nghia la
        /// da co duong thu tien khac, khong duoc ghi de.
        /// </summary>
        private HIS_EXP_MEST GetSaleExpMest(HIS_TRANS_REQ transReq)
        {
            string sql = "SELECT E.* FROM HIS_EXP_MEST E"
                + " INNER JOIN HIS_SERVICE_REQ S ON S.ID = E.PRESCRIPTION_ID"
                + " WHERE S.TRANS_REQ_ID = :param1"
                + " AND E.EXP_MEST_TYPE_ID = :param2"
                + " AND E.EXP_MEST_STT_ID = :param3"
                + " AND NVL(E.IS_DELETE, 0) = 0"
                + " AND NVL(S.IS_DELETE, 0) = 0";

            List<HIS_EXP_MEST> raws = DAOWorker.SqlDAO.GetSql<HIS_EXP_MEST>(sql,
                transReq.ID,
                IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__BAN,
                IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__REQUEST);

            return IsNotNullOrEmpty(raws) ? raws.FirstOrDefault() : null;
        }

        /// <summary>
        /// Doc lai phieu xuat theo id - dung khi nghiep vu duyet khong tra ve ban da cap nhat.
        /// </summary>
        private HIS_EXP_MEST GetSaleExpMestById(long expMestId)
        {
            string sql = "SELECT * FROM HIS_EXP_MEST WHERE ID = :param1";
            List<HIS_EXP_MEST> raws = DAOWorker.SqlDAO.GetSql<HIS_EXP_MEST>(sql, expMestId);
            return IsNotNullOrEmpty(raws) ? raws.FirstOrDefault() : null;
        }

        /// <summary>
        /// isAuto = true: bo qua kiem tra phien lam viec, vi day la luong may goi may.
        /// </summary>
        private bool Approve(HIS_EXP_MEST saleExpMest, ref HisExpMestResultSDO resultData)
        {
            HisExpMestApproveSDO sdo = new HisExpMestApproveSDO();
            sdo.ExpMestId = saleExpMest.ID;
            sdo.ReqRoomId = saleExpMest.REQ_ROOM_ID;

            return this.hisExpMestApprove.Run(sdo, true, ref resultData);
        }

        /// <summary>
        /// Bien lai thu tien cho phieu xuat ban.
        ///
        /// So tien lay tu yeu cau thanh toan - dung bang so nguoi benh da tra qua ma QR,
        /// khong tinh lai tu don hay tu phieu, de ba noi khong bao gio lech nhau.
        ///
        /// So thu, phong thu ngan lay theo cung cach cac luong ngan hang hien co van lam:
        /// cau hinh QR_PAYMENT.BILL_INFO, uu tien so thu rieng cua phong neu phong co khai.
        /// </summary>
        private void CreateBill(HIS_TRANS_REQ transReq, V_HIS_ROOM requestRoom, V_HIS_TREATMENT_FEE_1 treatmentFee,
            HIS_EXP_MEST saleExpMest, string bankTransactionCode, string bankTransactionTime, ref HIS_TRANSACTION bill)
        {
            //So thu rieng cua nha thuoc neu vien co khai; khong khai thi dung chung voi vien phi
            HisTransReqCFG.QrPayInfo billInfo = HisTransReqCFG.QRPAYMENT_OUT_STOCK_PRES_BILL_INFO;
            if (billInfo == null || billInfo.AccountBook == null || billInfo.CashierRoom == null)
            {
                throw new Exception("Chua khai bao cau hinh so thu cho thanh toan QR"
                    + " (MOS.HIS_TRANSACTION.QR_PAYMENT.OUT_STOCK_PRES_BILL_INFO hoac MOS.HIS_TRANSACTION.QR_PAYMENT.BILL_INFO).");
            }

            HIS_TRANSACTION tran = new HIS_TRANSACTION();

            tran.TRANSACTION_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TT;
            tran.SALE_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_SALE_TYPE.ID__SALE_EXP;
            tran.AMOUNT = transReq.AMOUNT;
            tran.SERE_SERV_AMOUNT = 0;

            tran.PAY_FORM_ID = IMSys.DbConfig.HIS_RS.HIS_PAY_FORM.ID__QR;
            tran.TRANS_REQ_ID = transReq.ID;
            tran.TREATMENT_ID = transReq.TREATMENT_ID;
            tran.TRANSACTION_TIME = Inventec.Common.DateTime.Get.Now().Value;
            tran.IS_ACTIVE = HisTransReqCFG.QRPAYMENT_STATUS_OPTION == HisTransReqCFG.QrStatusOption.IS_ACTIVE_FALSE
                ? IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__FALSE
                : IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE;

            tran.BANK_TRANSACTION_CODE = bankTransactionCode;
            tran.BANK_TRANSACTION_TIME = Inventec.Common.TypeConvert.Parse.ToInt64(bankTransactionTime);

            tran.ACCOUNT_BOOK_ID = billInfo.AccountBook.ID;
            tran.BILL_TYPE_ID = billInfo.AccountBook.BILL_TYPE_ID;
            tran.CASHIER_LOGINNAME = billInfo.Loginname;
            tran.CASHIER_USERNAME = billInfo.Username;
            tran.CASHIER_ROOM_ID = billInfo.CashierRoom.ID;

            if (requestRoom != null)
            {
                if (requestRoom.QR_ACCOUNT_BOOK_ID.HasValue)
                {
                    tran.ACCOUNT_BOOK_ID = requestRoom.QR_ACCOUNT_BOOK_ID.Value;
                }
                if (HisTransReqCFG.QRPAYMENT_CASHIER_ROOM_OPTION == HisTransReqCFG.QrCashierRoomOption.BY_CASHIER_ROOM
                    && requestRoom.DEFAULT_CASHIER_ROOM_ID.HasValue)
                {
                    tran.CASHIER_ROOM_ID = requestRoom.DEFAULT_CASHIER_ROOM_ID.Value;
                }
            }

            if (HisTransReqCFG.QRPAYMENT_STATUS_OPTION == HisTransReqCFG.QrStatusOption.IS_ACTIVE_FALSE)
            {
                tran.BEFORE_UL_CASHIER_ROOM_ID = tran.CASHIER_ROOM_ID;
                tran.BEFORE_UL_CASHIER_LOGINNAME = tran.CASHIER_LOGINNAME;
                tran.BEFORE_UL_CASHIER_USERNAME = tran.CASHIER_USERNAME;
            }
            //Khoa rieng cua nha thuoc; khong khai thi tra ve khoa chung QRPAYMENT_CASHIER_OPTION.
            //Tach ra vi khoa chung chi phoi ca tam ung va tam thu dich vu - vien muon nha thuoc
            //ghi ten nguoi thu khac cac luong kia thi khong the dung chung mot khoa.
            if (HisTransReqCFG.QRPAYMENT_OUT_STOCK_PRES_CASHIER_OPTION && !String.IsNullOrWhiteSpace(transReq.REQUEST_LOGINNAME))
            {
                tran.CASHIER_LOGINNAME = transReq.REQUEST_LOGINNAME;
                tran.CASHIER_USERNAME = transReq.REQUEST_USERNAME;
            }

            HIS_TREATMENT treatment = null;
            if (treatmentFee != null)
            {
                AutoMapper.Mapper.CreateMap<V_HIS_TREATMENT_FEE_1, HIS_TREATMENT>();
                treatment = AutoMapper.Mapper.Map<HIS_TREATMENT>(treatmentFee);

                tran.BUYER_ACCOUNT_NUMBER = treatmentFee.TDL_PATIENT_ACCOUNT_NUMBER;
                tran.BUYER_ADDRESS = treatmentFee.TDL_PATIENT_ADDRESS;
                tran.BUYER_NAME = treatmentFee.TDL_PATIENT_NAME;
                tran.BUYER_TAX_CODE = treatmentFee.TDL_PATIENT_TAX_CODE;
                tran.BUYER_ORGANIZATION = treatmentFee.TDL_PATIENT_WORK_PLACE ?? treatmentFee.TDL_PATIENT_WORK_PLACE_NAME;
                tran.BUYER_WORK_PLACE_ID = treatmentFee.TDL_PATIENT_WORK_PLACE_ID;
            }

            HisTransactionUtil.SetTdl(tran, saleExpMest);

            List<HIS_TRANSACTION> creates = new List<HIS_TRANSACTION>() { tran };
            if (!this.hisTransactionCreate.CreateListNotSetCashier(creates, treatment))
            {
                throw new Exception("Ghi bien lai cho phieu xuat ban that bai.");
            }

            bill = tran;
        }

        /// <summary>
        /// Lien ket bien lai voi phieu xuat.
        /// </summary>
        private void CreateTransactionExp(HIS_EXP_MEST saleExpMest, HIS_TRANSACTION bill)
        {
            HIS_TRANSACTION_EXP transactionExp = new HIS_TRANSACTION_EXP();
            transactionExp.EXP_MEST_ID = saleExpMest.ID;
            transactionExp.TDL_EXP_MEST_CODE = saleExpMest.EXP_MEST_CODE;
            transactionExp.TDL_MEDI_STOCK_ID = saleExpMest.MEDI_STOCK_ID;
            transactionExp.TRANSACTION_ID = bill.ID;

            if (!this.hisTransactionExpCreate.Create(transactionExp))
            {
                throw new Exception("Lien ket bien lai voi phieu xuat that bai.");
            }
        }

        /// <summary>
        /// Dong hang cua bien lai - lay tu chinh cac dong da duyet cua phieu xuat.
        /// </summary>
        private void CreateBillGoods(HIS_TRANSACTION bill, HisExpMestResultSDO approveResult)
        {
            if (approveResult == null)
            {
                return;
            }

            List<HIS_BILL_GOODS> goods = new List<HIS_BILL_GOODS>();

            if (IsNotNullOrEmpty(approveResult.ExpMedicines))
            {
                List<long> ids = approveResult.ExpMedicines.Select(o => o.ID).ToList();
                List<V_HIS_EXP_MEST_MEDICINE> views = new HisExpMestMedicineGet().GetViewByIds(ids);
                if (IsNotNullOrEmpty(views))
                {
                    goods.AddRange(views.Select(o => new HIS_BILL_GOODS
                    {
                        AMOUNT = o.AMOUNT,
                        BILL_ID = bill.ID,
                        DESCRIPTION = o.DESCRIPTION,
                        DISCOUNT = o.DISCOUNT,
                        GOODS_NAME = o.MEDICINE_TYPE_NAME,
                        GOODS_UNIT_NAME = o.SERVICE_UNIT_NAME,
                        PRICE = o.VIR_PRICE ?? 0
                    }));
                }
            }

            if (IsNotNullOrEmpty(approveResult.ExpMaterials))
            {
                List<long> ids = approveResult.ExpMaterials.Select(o => o.ID).ToList();
                List<V_HIS_EXP_MEST_MATERIAL> views = new HisExpMestMaterialGet().GetViewByIds(ids);
                if (IsNotNullOrEmpty(views))
                {
                    goods.AddRange(views.Select(o => new HIS_BILL_GOODS
                    {
                        AMOUNT = o.AMOUNT,
                        BILL_ID = bill.ID,
                        DESCRIPTION = o.DESCRIPTION,
                        DISCOUNT = o.DISCOUNT,
                        GOODS_NAME = o.MATERIAL_TYPE_NAME,
                        GOODS_UNIT_NAME = o.SERVICE_UNIT_NAME,
                        PRICE = o.VIR_PRICE ?? 0
                    }));
                }
            }

            if (IsNotNullOrEmpty(goods) && !this.hisBillGoodsCreate.CreateList(goods))
            {
                throw new Exception("Tao dong hang cho bien lai that bai.");
            }
        }

        /// <summary>
        /// Vien nao muon ngan hang bao co la xuat kho luon thi khai cau hinh
        /// MOS.HIS_SERVICE_REQ.QR_PAYMENT_OUT_STOCK_PRES_AUTO_EXPORT = 1.
        ///
        /// MAC DINH KHONG TU XUAT. Ly do: tien ve khong co nghia la thuoc da den tay nguoi benh
        /// - ho co the quet o nha roi hom sau moi ra lay. Tu xuat la tru kho truoc khi thuoc roi quay,
        /// so sach va hang that lech nhau trong khoang do.
        ///
        /// Xuat that bai thi CHI GHI NHAT KY, khong nem loi: tien da ve, phieu da duyet, bien lai da co.
        /// Huy ca giao dich chi vi khong tu xuat duoc la lam nguoi benh mat tien.
        /// Duoc si van bam thuc xuat tay duoc.
        /// </summary>
        private void AutoExportIfConfigured(HIS_EXP_MEST saleExpMest)
        {
            try
            {
                if (!HisServiceReqCFG.QR_PAYMENT_OUT_STOCK_PRES_AUTO_EXPORT)
                {
                    return;
                }

                if (saleExpMest.EXP_MEST_STT_ID != IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__EXECUTE)
                {
                    Inventec.Common.Logging.LogSystem.Warn(
                        "Phieu xuat ban chua o trang thai duyet nen khong tu thuc xuat. EXP_MEST_ID: " + saleExpMest.ID);
                    return;
                }

                HisExpMestExportSDO sdo = new HisExpMestExportSDO();
                sdo.ExpMestId = saleExpMest.ID;
                sdo.ReqRoomId = saleExpMest.REQ_ROOM_ID;
                sdo.IsFinish = true;

                HIS_EXP_MEST resultData = null;
                //isAuto = true: bo qua kiem tra phien lam viec, giong buoc duyet
                if (!new HisExpMestExport(param).Export(sdo, true, ref resultData))
                {
                    Inventec.Common.Logging.LogSystem.Warn(
                        "Tu thuc xuat phieu ban that bai, duoc si can bam tay tai man Danh sach xuat. EXP_MEST_ID: " + saleExpMest.ID);
                    return;
                }

                Inventec.Common.Logging.LogSystem.Info(
                    "Da tu thuc xuat phieu ban sau khi thanh toan ma QR. EXP_MEST_CODE: " + saleExpMest.EXP_MEST_CODE);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Ghi so bien lai len phieu xuat de man Danh sach xuat hien thi dung.
        /// </summary>
        private void UpdateExpMestBill(HIS_EXP_MEST saleExpMest, HIS_TRANSACTION bill)
        {
            AutoMapper.Mapper.CreateMap<HIS_EXP_MEST, HIS_EXP_MEST>();
            HIS_EXP_MEST before = AutoMapper.Mapper.Map<HIS_EXP_MEST>(saleExpMest);

            saleExpMest.BILL_ID = bill.ID;
            saleExpMest.CASHIER_LOGINNAME = bill.CASHIER_LOGINNAME;
            saleExpMest.CASHIER_USERNAME = bill.CASHIER_USERNAME;

            if (!this.hisExpMestUpdate.UpdateTransactionId(saleExpMest, before))
            {
                throw new Exception("Cap nhat bien lai cho phieu xuat ban that bai.");
            }
        }

        internal void Rollback()
        {
            try
            {
                this.hisBillGoodsCreate.RollbackData();
                this.hisTransactionExpCreate.RollbackData();
                this.hisTransactionCreate.RollbackData();
                this.hisExpMestApprove.RollBack();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
