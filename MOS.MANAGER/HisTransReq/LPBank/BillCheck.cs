using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisTransaction;
using MOS.MANAGER.HisTreatment;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTransReq.LPBank
{
    class BillCheck : BusinessBase
    {
        internal BillCheck(CommonParam param)
            : base(param)
        {
        }

        internal bool ValidConfig(object data, TDO.BillResultTDO resultData, HIS_TRANS_REQ raw)
        {
            bool valid = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (LPUtil.LPBSecretKey == null) throw new ArgumentNullException("Chua cau hinh key=\"MOS.MANAGER.LPBANK.SECRET_KEY\"");
                if (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TREATMENT)
                {
                    if (HisTransReqCFG.QRPAYMENT_BILL_INFO == null) throw new ArgumentNullException("QRPAYMENT_BILL_INFO null");
                    if (HisTransReqCFG.QRPAYMENT_BILL_INFO.AccountBook == null) throw new ArgumentNullException("QRPAYMENT_BILL_INFO.AccountBook null");
                    if (HisTransReqCFG.QRPAYMENT_BILL_INFO.CashierRoom == null) throw new ArgumentNullException("QRPAYMENT_BILL_INFO.CashierRoom null");
                    if (HisTransReqCFG.QRPAYMENT_BILL_INFO.Loginname == null) throw new ArgumentNullException("QRPAYMENT_BILL_INFO.Loginname null");
                    var cashierBill = HisEmployeeCFG.DATA.Where(o => o.LOGINNAME == HisTransReqCFG.QRPAYMENT_BILL_INFO.Loginname);
                    if (cashierBill == null || cashierBill.Count() != 1) throw new ArgumentNullException("QRPAYMENT_BILL_INFO.Loginname is not valid");
                    if (HisTransReqCFG.QRPAYMENT_BILL_INFO.AccountBook.IS_NOT_GEN_TRANSACTION_ORDER == Constant.IS_TRUE) throw new ArgumentNullException(String.Format("So thu {0} khong tu dong tao so", HisTransReqCFG.QRPAYMENT_BILL_INFO.AccountBook.ACCOUNT_BOOK_CODE));
                }
                else if (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE
                    || raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE_REQ
                    || raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_DEPOSIT)
                {
                    if (HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO == null) throw new ArgumentNullException("QRPAYMENT_DEPOSIT_INFO null");
                    if (HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.AccountBook == null) throw new ArgumentNullException("QRPAYMENT_DEPOSIT_INFO.AccountBook null");
                    if (HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.CashierRoom == null) throw new ArgumentNullException("QRPAYMENT_DEPOSIT_INFO.CashierRoom null");
                    if (HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.Loginname == null) throw new ArgumentNullException("QRPAYMENT_DEPOSIT_INFO.Loginname null");
                    var cashierDeposit = HisEmployeeCFG.DATA.Where(o => o.LOGINNAME == HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.Loginname);
                    if (cashierDeposit == null || cashierDeposit.Count() != 1) throw new ArgumentNullException("QRPAYMENT_DEPOSIT_INFO.Loginname is not valid");
                    if (HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.AccountBook.IS_NOT_GEN_TRANSACTION_ORDER == Constant.IS_TRUE) throw new ArgumentNullException(String.Format("So thu {0} khong tu dong tao so", HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.AccountBook.ACCOUNT_BOOK_CODE));
                }
            }
            catch (ArgumentNullException ex)
            {
                resultData.code = LPUtil.PaymentCode__PaymentExeption;
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                Inventec.Common.Logging.LogSystem.Warn(ex);
                valid = false;
            }
            catch (Exception ex)
            {
                resultData.code = LPUtil.PaymentCode__PaymentExeption;
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                valid = false;
            }
            return valid;
        }

        internal bool ValidInput(TDO.PayBillTDO data, TDO.BillResultTDO resultData)
        {
            bool valid = true;
            if (resultData == null)
                resultData = new TDO.BillResultTDO();
            try
            {
                if (!IsNotNull(data)) throw new ArgumentNullException("data");
                if (String.IsNullOrEmpty(data.key)) throw new ArgumentNullException("data.key");
                if (String.IsNullOrEmpty(data.requestId)) throw new ArgumentNullException("data.requestId");
                if (!IsNotNull(data.transDate)) throw new ArgumentNullException("data.transDate");
                if (String.IsNullOrEmpty(data.transId)) throw new ArgumentNullException("data.transId");
                if (String.IsNullOrEmpty(data.checksum)) throw new ArgumentNullException("data.checksum");
            }
            catch (ArgumentNullException ex)
            {
                resultData.code = LPUtil.PaymentCode__InvalidInput;
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                Inventec.Common.Logging.LogSystem.Warn(ex);
                valid = false;
            }
            catch (Exception ex)
            {
                resultData.code = LPUtil.PaymentCode__PaymentExeption;
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                valid = false;
            }
            return valid;
        }

        internal bool ValidInput(TDO.GetBillTDO data, TDO.BillResultTDO resultData)
        {
            bool valid = true;
            if (resultData == null)
                resultData = new TDO.BillResultTDO();
            try
            {
                if (!IsNotNull(data)) throw new ArgumentNullException("data");
                if (String.IsNullOrEmpty(data.key)) throw new ArgumentNullException("data.key");
                if (String.IsNullOrEmpty(data.checksum)) throw new ArgumentNullException("data.checksum");
            }
            catch (ArgumentNullException ex)
            {
                resultData.code = LPUtil.PaymentCode__InvalidInput;
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                Inventec.Common.Logging.LogSystem.Warn(ex);
                valid = false;
            }
            catch (Exception ex)
            {
                resultData.code = LPUtil.PaymentCode__PaymentExeption;
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                valid = false;
            }
            return valid;
        }

        internal bool CheckSum(HIS_TRANS_REQ raw, string checksumParam, string key, string requestId, string transId, string amount, TDO.BillResultTDO resultData)
        {
            bool valid = true;
            try
            {
                List<string> checkList = new List<string>();
                checkList.Add(LPUtil.LPBSecretKey);
                if (!String.IsNullOrWhiteSpace(key))
                {
                    checkList.Add(key);
                }
                if (!String.IsNullOrWhiteSpace(requestId))
                {
                    checkList.Add(requestId);
                }
                if (!String.IsNullOrWhiteSpace(transId))
                {
                    checkList.Add(transId);
                }
                if (!String.IsNullOrWhiteSpace(amount))
                {
                    checkList.Add(amount);
                }

                string checkdata = String.Join("|", checkList);
                string checksum = raw.BANK == MOS.MANAGER.HisTransReq.QrPayment.BankUtil.BANK_SHB_STR ? CommonUtil.CreateSHA256(checkdata) : CommonUtil.CreateMD5(checkdata);

                valid = checksum.ToLower() == checksumParam.ToLower();
                if (!valid)
                {
                    resultData.code = LPUtil.PaymentCode__AuthenticationFailed;
                    Inventec.Common.Logging.LogSystem.Error("Kiểm tra dữ liệu truyền vào so với dữ liệu kiểm tra không hợp lệ (data.checksum):" + checksum);
                }
            }
            catch (Exception ex)
            {
                resultData.code = LPUtil.PaymentCode__PaymentExeption;
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                valid = false;
            }
            return valid;
        }

        internal bool VerifyTreatmentFee(long? treatmentId, ref V_HIS_TREATMENT_FEE_1 treatmentFee)
        {
            bool valid = true;
            try
            {
                if (treatmentId.HasValue)
                {
                    treatmentFee = new HisTreatmentGet().GetFeeView1ById(treatmentId.Value);
                }
                if (treatmentFee == null)
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    throw new Exception("TreatmentId invalid: " + treatmentId);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        internal bool VerifyCodeTransReq(string code, ref HIS_TRANS_REQ data, TDO.BillResultTDO resultData)
        {
            bool valid = true;
            try
            {
                data = new HisTransReqGet().GetByCode(code);
                if (data == null)
                {
                    resultData.code = LPUtil.PaymentCode__InvoiceCodeNotExist;
                    Logging("Code invalid." + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => code), code), LogType.Error);
                    valid = false;
                }
            }
            catch (Exception ex)
            {
                resultData.code = LPUtil.PaymentCode__InvoiceCodeNotExist;
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                valid = false;
            }
            return valid;
        }

        internal bool VerifyTransaction(long transReqId, ref List<HIS_TRANSACTION> transactions, decimal? amout)
        {
            bool valid = true;
            try
            {
                HisTransactionFilterQuery filter = new HisTransactionFilterQuery();
                filter.TRANS_REQ_ID = transReqId;
                transactions = new HisTransactionGet().Get(filter);
                if (!IsNotNullOrEmpty(transactions))
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_LoiThongTinGiaoDich);
                    throw new Exception("khong lay dc HIS_TRANSACTION theo transReqId invalid: " + transReqId);
                }
                else
                {
                    List<HIS_TRANSACTION> tranIsActives = transactions.Where(o => o.IS_ACTIVE == Constant.IS_TRUE).ToList();
                    List<HIS_TRANSACTION> tranBankTransactionCodes = transactions.Where(o => !string.IsNullOrWhiteSpace(o.BANK_TRANSACTION_CODE)).ToList();

                    if (IsNotNullOrEmpty(tranIsActives))
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_LoiThongTinGiaoDich);
                        Logging("Tồn tại giao dịch có trạng thái khác khóa(IS_ACTIVE khác 0)" + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => tranIsActives), tranIsActives), LogType.Error);
                        return false;
                    }
                    if (IsNotNullOrEmpty(tranBankTransactionCodes))
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_LoiThongTinGiaoDich);
                        Logging("Tồn tại giao dịch có thông tin xác nhận ngân hàng(BANK_TRANSACTION_CODE khác null)" + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => tranBankTransactionCodes), tranBankTransactionCodes), LogType.Error);
                        return false;
                    }

                    decimal totalAmount = transactions.Sum(s => s.AMOUNT - (s.KC_AMOUNT ?? 0) - (s.TDL_BILL_FUND_AMOUNT ?? 0) - (s.EXEMPTION ?? 0));
                    if (Math.Abs((amout ?? 0) - totalAmount) > Constant.BANK_PRICE_DIFFERENCE)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_SoTienKhongHopLe);
                        Inventec.Common.Logging.LogSystem.Error(string.Format("số tiền yêu cầu tạm ứng(AMOUNT = {0}) khác với tổng số tiền phải thu(AMOUNT - KC_AMOUNT - TDL_BILL_FUND_AMOUNT - EXEMPTION) của tất cả các giao dịch = {1}", amout, totalAmount));
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }
    }
}
