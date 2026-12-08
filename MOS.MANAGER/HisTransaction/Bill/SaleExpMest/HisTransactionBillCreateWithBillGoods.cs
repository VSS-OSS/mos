using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.CodeGenerator.HisTreatment;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisAccountBook;
using MOS.MANAGER.HisBillGoods;
using MOS.MANAGER.HisExpMest;
using MOS.MANAGER.HisExpMest.Common;
using MOS.MANAGER.HisExpMest.Common.Auto;
using MOS.MANAGER.HisExpMest.Common.Export;
using MOS.MANAGER.HisExpMest.Common.Get;
using MOS.MANAGER.HisExpMest.Common.Update;
using MOS.MANAGER.HisExpMestMaterial;
using MOS.MANAGER.HisExpMestMedicine;
using MOS.MANAGER.HisTransactionExp;
using MOS.MANAGER.HisTreatment;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTransaction.Bill.SaleExpMest
{
    class HisTransactionBillCreateWithBillGoods : BusinessBase
    {
        private HisTransactionCreate hisTransactionCreate;
        private HisBillGoodsCreate hisBillGoodsCreate;
        private HisExpMestUpdate hisExpMestUpdate;
        private HisTransactionExpCreate hisTransactionExpCreate;

        private HIS_TRANSACTION recentHisTransaction;

        internal HisTransactionBillCreateWithBillGoods()
            : base()
        {
            this.Init();
        }

        internal HisTransactionBillCreateWithBillGoods(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisTransactionCreate = new HisTransactionCreate(param);
            this.hisBillGoodsCreate = new HisBillGoodsCreate(param);
            this.hisExpMestUpdate = new HisExpMestUpdate(param);
            this.hisTransactionExpCreate = new HisTransactionExpCreate(param);
        }

        internal bool Run(HisTransactionBillGoodsSDO data, ref V_HIS_TRANSACTION resultData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                List<HIS_EXP_MEST> expMests = new List<HIS_EXP_MEST>();
                V_HIS_ACCOUNT_BOOK hisAccountBook = null;
                HIS_TREATMENT treatment = null;
                HIS_TRANSACTION originalTransaction = null;
                HisTreatmentCheck treatmentChecker = new HisTreatmentCheck(param);
                HisTransactionCheck checker = new HisTransactionCheck(param);
                HisTransactionBillCheck billChecker = new HisTransactionBillCheck(param);
                HisTransactionBillCreateWithBillGoodsCheck billGoodsChecker = new HisTransactionBillCreateWithBillGoodsCheck(param);
                valid = valid && IsNotNull(data);
                valid = valid && IsNotNull(data.HisTransaction);
                valid = valid && IsNotNullOrEmpty(data.HisBillGoods);
                valid = valid && IsNotNullOrEmpty(data.ExpMestIds);
                valid = valid && billGoodsChecker.IsValidData(data, ref expMests);
                valid = valid && checker.HasNotFinancePeriod(data.HisTransaction);
                valid = valid && checker.IsUnlockAccountBook(data.HisTransaction.ACCOUNT_BOOK_ID, ref hisAccountBook);
                valid = valid && (!data.HisTransaction.TREATMENT_ID.HasValue || treatmentChecker.VerifyId(data.HisTransaction.TREATMENT_ID.Value, ref treatment));
                valid = valid && billChecker.IsGetNumOrderFromOldSystem(data.HisTransaction, hisAccountBook);
                valid = valid && checker.IsValidNumOrder(data.HisTransaction, hisAccountBook);
                if (data.OriginalTransactionId.HasValue)
                {
                    valid = valid && checker.VerifyId(data.OriginalTransactionId.Value, ref originalTransaction);
                    valid = valid && checker.IsBill(new List<HIS_TRANSACTION>() { originalTransaction });
                    valid = valid && checker.IsCancel(originalTransaction);
                    valid = valid && checker.HasReplaceReason(data.ReplaceReason);
                    valid = valid && checker.HasNoReplaceTransaction(data.OriginalTransactionId.Value);
                }
                if (valid)
                {
                    this.ProcessHisTransaction(data, hisAccountBook, treatment, ref expMests, originalTransaction);
                    this.ProcessHisTransactionExp(expMests);
                    this.ProcessBillGoods(data);
                    this.ProcessExpMestSale(expMests);
                    this.PassResult(ref resultData);
                    result = true;
                    new EventLogGenerator(EventLog.Enum.HisTransaction_TaoHoaDonPhieuXuatBan, this.GetEventLog(expMests)).TransactionCode(this.recentHisTransaction.TRANSACTION_CODE).Run();
                    this.AutoExportExpMest(expMests);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                this.RollbackData();
                param.HasException = true;
                result = false;
            }
            return result;
        }

        private void ProcessHisTransactionExp(List<HIS_EXP_MEST> expMests)
        {
            if (IsNotNullOrEmpty(expMests))
            {
                List<HIS_TRANSACTION_EXP> transactionExps = expMests.Select(o => new HIS_TRANSACTION_EXP
                {
                    EXP_MEST_ID = o.ID,
                    TDL_EXP_MEST_CODE = o.EXP_MEST_CODE,
                    TDL_MEDI_STOCK_ID = o.MEDI_STOCK_ID,
                    TRANSACTION_ID = this.recentHisTransaction.ID
                }).ToList();

                if (!this.hisTransactionExpCreate.CreateList(transactionExps))
                {
                    throw new Exception("Rollback du lieu");
                }
            }
        }

        private void ProcessHisTransaction(HisTransactionBillGoodsSDO data, V_HIS_ACCOUNT_BOOK accountBook, HIS_TREATMENT treatment, ref  List<HIS_EXP_MEST> expMests, HIS_TRANSACTION originalTransaction)
        {
            decimal totalGoodPrice = IsNotNull(data.HisBillGoods) ? data.HisBillGoods.Sum(s => ((s.PRICE * s.AMOUNT * (1 + (s.VAT_RATIO ?? 0))) - (s.DISCOUNT ?? 0))) : 0;

            HIS_TRANSACTION hisTransaction = data.HisTransaction;
            hisTransaction.TRANSACTION_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TT;
            hisTransaction.SALE_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_SALE_TYPE.ID__SALE_EXP;
            hisTransaction.AMOUNT = totalGoodPrice - (expMests.Sum(o => (o.DISCOUNT ?? 0)));
            hisTransaction.TREATMENT_ID = expMests.FirstOrDefault().TDL_TREATMENT_ID;
            hisTransaction.SERE_SERV_AMOUNT = 0;
            HisTransactionUtil.SetTdl(hisTransaction, expMests.FirstOrDefault());

            // Cap nhat thong tin giao dich goc
            if (originalTransaction != null)
            {
                hisTransaction.REPLACE_REASON = data.ReplaceReason;
                hisTransaction.REPLACE_TIME = Inventec.Common.DateTime.Get.Now();
                hisTransaction.ORIGINAL_TRANSACTION_ID = originalTransaction.ID;
                hisTransaction.TDL_ORIGINAL_EI_NUM_ORDER = originalTransaction.EINVOICE_NUM_ORDER;
                hisTransaction.TDL_ORIGINAL_EI_TIME = originalTransaction.EINVOICE_TIME;
                hisTransaction.TDL_ORIGINAL_EI_CODE = originalTransaction.INVOICE_CODE;
            }

            // ===== BỔ SUNG: Sinh mã tra cứu hóa đơn (Mobifone) =====
            if (data.HisTransaction.ACCOUNT_BOOK_ID > 0)
            {
                HisAccountBookGet getAccountBook = new HisAccountBookGet(param);
                V_HIS_ACCOUNT_BOOK VaccountBook = getAccountBook.GetViewById(data.HisTransaction.ACCOUNT_BOOK_ID);

                // Kiểm tra hóa đơn điện tử Mobifone
                if (accountBook != null && accountBook.EINVOICE_TYPE_ID == 5)
                {
                    // Sinh seedCode từ ngày hiện tại
                    long? nowLong = Inventec.Common.DateTime.Get.Now();
                    DateTime? now = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(nowLong.Value);
                    string seedCode = EndCodeGenerator.GenerateSeedCodeFromDate(now);

                    // Gọi package sinh mã tra cứu
                    string invoiceLookupCode = EndCodeGenerator.GenerateInvoiceLookupCode(seedCode);

                    // Gán vào giao dịch
                    data.HisTransaction.INVOICE_LOOKUP_CODE = invoiceLookupCode;

                    Inventec.Common.Logging.LogSystem.Info(string.Format("[EINVOICE_LOOKUP] SeedCode={0}, LookupCode={1}", seedCode, invoiceLookupCode));
                }
            }

            if (!hisTransactionCreate.Create(hisTransaction, treatment))
            {
                throw new Exception("Rollback du lieu. Ket thuc nghiep vu");
            }
            this.recentHisTransaction = hisTransaction;
        }

        private void ProcessBillGoods(HisTransactionBillGoodsSDO data)
        {
            if (IsNotNullOrEmpty(data.HisBillGoods))
            {
                data.HisBillGoods.ForEach(o => o.BILL_ID = this.recentHisTransaction.ID);
                if (!this.hisBillGoodsCreate.CreateList(data.HisBillGoods))
                {
                    throw new Exception("Khong tao duoc HisBillGoods cho giao dich thanh toan. Du lieu se bi Rollback.");
                }
            }
        }

        private void ProcessExpMestSale(List<HIS_EXP_MEST> expMests)
        {
            if (IsNotNullOrEmpty(expMests))
            {
                List<long> expMestIds = expMests.Select(o => o.ID).ToList();
                //Chi gan BILL_ID khi phieu chua co hoa don (tranh 2 request thu tien dong thoi cung gan vao 1 phieu)
                //DAO chua co ExecuteWithCount(sql, Dictionary): truyen ps.Values theo thu tu them khoa (= thu tu placeholder), DAO bind theo vi tri
                Dictionary<string, object> ps = new Dictionary<string, object>();
                string query = "UPDATE HIS_EXP_MEST SET BILL_ID = :" + SqlBind.AddP(ps, this.recentHisTransaction.ID)
                    + ", CASHIER_LOGINNAME = :" + SqlBind.AddP(ps, this.recentHisTransaction.CASHIER_LOGINNAME)
                    + ", CASHIER_USERNAME = :" + SqlBind.AddP(ps, this.recentHisTransaction.CASHIER_USERNAME)
                    + " WHERE BILL_ID IS NULL AND " + SqlBind.AddIn(ps, "ID", expMestIds);
                int count = DAOWorker.SqlDAO.ExecuteWithCount(query, ps.Values.ToArray());
                if (count < 0)
                {
                    throw new Exception("Update BILL_ID cho SaleExpMest that bai. Du lieu se bi Rollback.");
                }
                if (count != expMestIds.Count)
                {
                    //Tra lai cac phieu vua gan BILL_ID de rollback giao dich
                    if (count > 0 && !DAOWorker.SqlDAO.Execute("UPDATE HIS_EXP_MEST SET BILL_ID = NULL, CASHIER_LOGINNAME = NULL, CASHIER_USERNAME = NULL WHERE BILL_ID = :param1", this.recentHisTransaction.ID))
                    {
                        LogSystem.Warn("Rollback BILL_ID cho SaleExpMest that bai, can kiem tra lai. BILL_ID: " + this.recentHisTransaction.ID);
                    }
                    List<HIS_EXP_MEST> hasBills = (new HisExpMestGet().GetByIds(expMestIds) ?? new List<HIS_EXP_MEST>()).Where(o => o.BILL_ID.HasValue && o.BILL_ID != this.recentHisTransaction.ID).ToList();
                    MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisExpMest_PhieuXuatBanDaCoHoaDonThanhToan, string.Join(",", hasBills.Select(o => o.EXP_MEST_CODE)), "");
                    throw new Exception("Update BILL_ID cho SaleExpMest khong du so dong (" + count + "/" + expMestIds.Count + "), phieu da duoc thu tien o giao dich khac. Du lieu se bi Rollback.");
                }
            }
        }

        private void AutoExportExpMest(List<HIS_EXP_MEST> expMests)
        {
            try
            {
                if (!HisExpMestCFG.IS_AUTO_EXPORT_EXP_MEST_SALE) return;
                foreach (var expMest in expMests)
                {
                    try
                    {
                        if (expMest.EXP_MEST_STT_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__REQUEST)
                        {
                            HisExpMestResultSDO resultData = null;
                            bool approve = new HisExpMestAutoProcess().Run(expMest, ref resultData, true);
                            if (!approve)
                            {
                                MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisExpMest_TuDongDuyetThatBai);
                                return;
                            }
                            expMest.EXP_MEST_STT_ID = resultData.ExpMest.EXP_MEST_STT_ID;
                        }

                        if (expMest.EXP_MEST_STT_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__EXECUTE)
                        {
                            HIS_EXP_MEST resultData = null;
                            HisExpMestExportSDO sdo = new HisExpMestExportSDO();
                            sdo.ExpMestId = expMest.ID;
                            sdo.ReqRoomId = expMest.REQ_ROOM_ID;
                            sdo.IsFinish = true;
                            if (!new HisExpMestExport().Export(sdo, true, ref resultData))
                            {
                                MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisExpMest_TuDongXuatThatBai);
                                return;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Inventec.Common.Logging.LogSystem.Error(LogUtil.TraceData("ExpMest", expMest), ex);
                    }
                }

            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void PassResult(ref V_HIS_TRANSACTION resultData)
        {
            resultData = new HisTransactionGet().GetViewById(this.recentHisTransaction.ID);
        }

        private string GetEventLog(List<HIS_EXP_MEST> expMests)
        {
            string log = "";
            try
            {
                List<string> logs = new List<string>();
                foreach (var item in expMests)
                {
                    logs.Add(string.Format("EXP_MEST_CODE: {0}", item.EXP_MEST_CODE));
                }
                log = String.Join(". ", logs);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                log = "";
            }
            return log;
        }

        internal void RollbackData()
        {
            this.hisExpMestUpdate.RollbackData();
            this.hisBillGoodsCreate.RollbackData();
            this.hisTransactionExpCreate.RollbackData();
            this.hisTransactionCreate.RollbackData();
        }
    }
}
