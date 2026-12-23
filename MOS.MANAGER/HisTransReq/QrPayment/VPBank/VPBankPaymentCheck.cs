using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisDepositReq;
using MOS.MANAGER.HisGender;
using MOS.MANAGER.HisPatient;
using MOS.MANAGER.HisServiceRoom;
using MOS.MANAGER.HisTransReq;
using MOS.MANAGER.HisTransReq.QrPayment;
using MOS.MANAGER.HisTreatment;
using MOS.SDO;
using MOS.TDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace MOS.MANAGER.HisTransReq.QrPayment.VPBank
{
    class VPBankPaymentCheck : BusinessBase
    {
        public VPBankPaymentCheck()
            : base()
        {

        }

        public VPBankPaymentCheck(CommonParam param)
            : base(param)
        {

        }

        internal bool VerifyRequireField(QrPaymentVPBankTDO tdo, ref QrPaymentVPBankResultTDO result)
        {
            bool valid = true;
            try
            {
                if (tdo == null) throw new ArgumentNullException("tdo");
                if (!IsNotNull(tdo.dateTime)) throw new ArgumentNullException("tdo.dateTime");
                if (!IsNotNull(tdo.type)) throw new ArgumentNullException("tdo.type");
                if (!IsNotNull(tdo.ourReference)) throw new ArgumentNullException("tdo.ourReference");
                if (!IsNotNull(tdo.result)) throw new ArgumentNullException("tdo.result");
                if (!IsNotNull(tdo.mid)) throw new ArgumentNullException("tdo.mid");
                if (!IsNotNull(tdo.tid)) throw new ArgumentNullException("tdo.tid");
                if (!IsNotNull(tdo.amount)) throw new ArgumentNullException("tdo.amount");
                //billNumber la N trong dac ta nhung bat buoc de xac dinh yeu cau thanh toan (QR dong)
                if (!IsNotNull(tdo.billNumber)) throw new ArgumentNullException("tdo.billNumber");

                decimal amount;
                if (!decimal.TryParse(tdo.amount, NumberStyles.Number, CultureInfo.InvariantCulture, out amount) || amount <= 0)
                {
                    LogSystem.Warn("So tien khong hop le: " + tdo.amount);
                    result = new QrPaymentVPBankResultTDO(VPBTransactionStatus.FIELD_FORMAT_ERROR.ToCodeString(), VPBTransactionStatus.FIELD_FORMAT_ERROR.ToDescriptionString(), tdo.ourReference);
                    return false;
                }
            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                LogSystem.Warn(ex);
                valid = false;
                result = new QrPaymentVPBankResultTDO(VPBTransactionStatus.MISSING_FIELD.ToCodeString(), VPBTransactionStatus.MISSING_FIELD.ToDescriptionString(), tdo != null ? tdo.ourReference : null);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
                result = new QrPaymentVPBankResultTDO(VPBTransactionStatus.EXCEPTION.ToCodeString(), VPBTransactionStatus.EXCEPTION.ToDescriptionString(), tdo != null ? tdo.ourReference : null);
            }
            return valid;
        }

        internal bool VerifyTransReq(QrPaymentVPBankTDO tdo, ref HIS_TRANS_REQ transReq, ref QrPaymentVPBankResultTDO result)
        {
            bool valid = true;
            try
            {
                string transReqCode = null;
                try
                {
                    transReqCode = BankUtil.VPBankBillNumberDecode(tdo.billNumber.Trim());
                }
                catch (ArgumentException ex)
                {
                    Inventec.Common.Logging.LogSystem.Error("billNumber khong hop le: " + tdo.billNumber + ". " + ex.Message);
                    result = new QrPaymentVPBankResultTDO(VPBTransactionStatus.INVALID_USER.ToCodeString(), VPBTransactionStatus.INVALID_USER.ToDescriptionString(), tdo.ourReference);
                    return false;
                }
                transReq = new HisTransReqGet().GetByCode(transReqCode);
                if (!IsNotNull(transReq))
                {
                    Inventec.Common.Logging.LogSystem.Error("Khong lay duoc thong tin giao dich: " + transReqCode);
                    result = new QrPaymentVPBankResultTDO(VPBTransactionStatus.INVALID_USER.ToCodeString(), VPBTransactionStatus.INVALID_USER.ToDescriptionString(), tdo.ourReference);
                    return false;
                }
                else if (transReq.TRANS_REQ_STT_ID.Value == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FINISHED
                    && transReq.BANK == BankUtil.BANK_VPBank_STR && transReq.BANK_TRANS_CODE == tdo.ourReference)
                {
                    //VPBank gui lai cung giao dich (retry) da xu ly thanh cong -> tra thanh cong, khong xu ly lai
                    Inventec.Common.Logging.LogSystem.Warn("Giao dich da duoc xu ly thanh cong truoc do: " + transReqCode + ", ourReference: " + tdo.ourReference);
                    result = new QrPaymentVPBankResultTDO(VPBTransactionStatus.SUCCESSFUL.ToCodeString(), VPBTransactionStatus.SUCCESSFUL.ToDescriptionString(), tdo.ourReference);
                    return false;
                }
                else if (transReq.TRANS_REQ_STT_ID.Value == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FINISHED)
                {
                    Inventec.Common.Logging.LogSystem.Error("Giao dich da duoc cap nhat thanh cong: " + transReqCode);
                    result = new QrPaymentVPBankResultTDO(VPBTransactionStatus.PAID.ToCodeString(), VPBTransactionStatus.PAID.ToDescriptionString(), tdo.ourReference);
                    return false;
                }
                else if (transReq.TRANS_REQ_STT_ID.Value == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED || transReq.TRANS_REQ_STT_ID.Value == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__CANCEL)
                {
                    Inventec.Common.Logging.LogSystem.Error("Giao dich da that bai/bi huy: " + transReqCode);
                    result = new QrPaymentVPBankResultTDO(VPBTransactionStatus.VALIDATION_ERROR.ToCodeString(), VPBTransactionStatus.VALIDATION_ERROR.ToDescriptionString(), tdo.ourReference);
                    return false;
                }
                else if ((!String.IsNullOrWhiteSpace(transReq.BANK) && transReq.BANK != BankUtil.BANK_VPBank_STR))
                {
                    Inventec.Common.Logging.LogSystem.Error("Giao dich khong phai ngan hang VPBank: " + transReq.BANK);
                    result = new QrPaymentVPBankResultTDO(VPBTransactionStatus.VALIDATION_ERROR.ToCodeString(), VPBTransactionStatus.VALIDATION_ERROR.ToDescriptionString(), tdo.ourReference);
                    return false;
                }
                else if (!String.IsNullOrWhiteSpace(transReq.TERMINAL_ID) && !transReq.TERMINAL_ID.Equals(tdo.tid.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    Inventec.Common.Logging.LogSystem.Error(String.Format("Sai thong tin Terminal. TERMINAL_ID: {0}, tid: {1}", transReq.TERMINAL_ID, tdo.tid));
                    result = new QrPaymentVPBankResultTDO(VPBTransactionStatus.INVALID_TERMINAL.ToCodeString(), VPBTransactionStatus.INVALID_TERMINAL.ToDescriptionString(), tdo.ourReference);
                    return false;
                }
            }
            catch (ArgumentNullException ex)
            {
                Inventec.Common.Logging.LogSystem.Error("Co loi exception xay ra: " + ex);
                result = new QrPaymentVPBankResultTDO(VPBTransactionStatus.EXCEPTION.ToCodeString(), VPBTransactionStatus.EXCEPTION.ToDescriptionString(), tdo.ourReference);
                return false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error("Co loi exception xay ra: " + ex);
                result = new QrPaymentVPBankResultTDO(VPBTransactionStatus.EXCEPTION.ToCodeString(), VPBTransactionStatus.EXCEPTION.ToDescriptionString(), tdo.ourReference);
                return false;
            }
            return valid;
        }

        internal bool VerifyTreatment(QrPaymentVPBankTDO tdo, HIS_TRANS_REQ transReq, ref QrPaymentVPBankResultTDO result)
        {
            bool valid = true;
            try
            {
                V_HIS_TREATMENT_FEE_1 fee = new HisTreatmentGet(param).GetFeeView1ById(transReq.TREATMENT_ID.Value);
                //Kiểm tra Hồ sơ đã khóa viện phí hay chưa
                if (fee.IS_ACTIVE != Constant.IS_TRUE && fee.IS_LOCK_HEIN == Constant.IS_TRUE && transReq.TRANS_REQ_TYPE != IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TREATMENT)
                {
                    result = new QrPaymentVPBankResultTDO(VPBTransactionStatus.PAID.ToCodeString(), VPBTransactionStatus.PAID.ToDescriptionString(), tdo.ourReference);
                    Inventec.Common.Logging.LogSystem.Info("Ho so da khoa vien phi");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error("Co loi exception xay ra: " + ex);
                result = new QrPaymentVPBankResultTDO(VPBTransactionStatus.EXCEPTION.ToCodeString(), VPBTransactionStatus.EXCEPTION.ToDescriptionString(), tdo.ourReference);
                return false;
            }
            return valid;
        }

        internal bool CheckSeseTransReq(QrPaymentVPBankTDO tdo, List<HIS_SESE_TRANS_REQ> hisSeseTransReq, ref QrPaymentVPBankResultTDO result)
        {
            bool valid = true;
            try
            {
                if (IsNotNullOrEmpty(hisSeseTransReq))
                {
                    List<long> sereServId = hisSeseTransReq.Select(s => s.SERE_SERV_ID).ToList();

                    StringBuilder sb = new StringBuilder();
                    sb.Append("SELECT * FROM HIS_SERE_SERV SESE WHERE");
                    sb.Append(" (EXISTS (SELECT 1 FROM HIS_SERE_SERV_BILL B WHERE SESE.ID = B.SERE_SERV_ID AND NVL(B.IS_CANCEL,0) = 0) ");
                    sb.Append(" OR EXISTS (SELECT 1 FROM HIS_SERE_SERV_DEPOSIT C WHERE SESE.ID = C.SERE_SERV_ID AND NVL(C.IS_CANCEL,0) = 0 ");
                    sb.Append(" AND NOT EXISTS (SELECT 1 FROM HIS_SESE_DEPO_REPAY D WHERE D.SERE_SERV_DEPOSIT_ID = C.ID AND NVL(D.IS_CANCEL,0) = 0))) ");
                    sb.Append(" AND %IN_CLAUSE% ");

                    Dictionary<string, object> ps = new Dictionary<string, object>(); //bind IN-list qua SqlBind.AddIn (thay AddInClause)
                    string sql = sb.ToString().Replace("%IN_CLAUSE%", SqlBind.AddIn(ps, "SESE.ID", sereServId));

                    List<HIS_SERE_SERV> ss = DAOWorker.SqlDAO.GetSql<HIS_SERE_SERV>(sql, ps);
                    if (IsNotNullOrEmpty(ss))
                    {
                        List<long> ssId = ss.Select(s => s.ID).ToList();
                        Inventec.Common.Logging.LogSystem.Error("Tồn tại dịch vụ đã được thanh toán. HIS_SERE_SERV.ID: " + string.Join(", ", ssId));
                        result = new QrPaymentVPBankResultTDO(VPBTransactionStatus.DUPLICATE_TRANSACTION.ToCodeString(), VPBTransactionStatus.DUPLICATE_TRANSACTION.ToDescriptionString(), tdo.ourReference);
                        valid = false;
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = new QrPaymentVPBankResultTDO(VPBTransactionStatus.VALIDATION_ERROR.ToCodeString(), VPBTransactionStatus.VALIDATION_ERROR.ToDescriptionString(), tdo.ourReference);
                param.HasException = true;
                valid = false;
            }
            return valid;
        }

        internal bool CheckAmount(QrPaymentVPBankTDO tdo, V_HIS_TREATMENT_FEE_1 treatmentFee, HIS_TRANS_REQ raw, List<HIS_SESE_TRANS_REQ> hisSeseTransReq, ref List<HIS_SERE_SERV> sereServ, ref HIS_DEPOSIT_REQ depositReq, ref QrPaymentVPBankResultTDO result)
        {
            bool valid = true;
            try
            {
                if (treatmentFee != null && (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE || raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE_REQ))
                {
                    if (!IsNotNullOrEmpty(hisSeseTransReq))
                    {
                        Inventec.Common.Logging.LogSystem.Error("Không có chi tiết giao dịch");
                        result = new QrPaymentVPBankResultTDO(VPBTransactionStatus.VALIDATION_ERROR.ToCodeString(), VPBTransactionStatus.VALIDATION_ERROR.ToDescriptionString(), tdo.ourReference);
                        return false;
                    }

                    List<long> sereServId = hisSeseTransReq.Select(s => s.SERE_SERV_ID).ToList();

                    StringBuilder sb = new StringBuilder();
                    sb.Append("SELECT * FROM HIS_SERE_SERV SESE WHERE SESE.TDL_TREATMENT_ID = :param1");
                    sb.Append(" AND NOT EXISTS (SELECT 1 FROM HIS_SERE_SERV_BILL B WHERE SESE.ID = B.SERE_SERV_ID AND NVL(B.IS_CANCEL,0) = 0) ");
                    sb.Append(" AND NOT EXISTS (SELECT 1 FROM HIS_SERE_SERV_DEPOSIT C WHERE SESE.ID = C.SERE_SERV_ID AND NVL(C.IS_CANCEL,0) = 0 ");
                    sb.Append(" AND NOT EXISTS (SELECT 1 FROM HIS_SESE_DEPO_REPAY D WHERE D.SERE_SERV_DEPOSIT_ID = C.ID AND NVL(D.IS_CANCEL,0) = 0)) ");
                    sb.Append(" AND NOT EXISTS (SELECT 1 FROM HIS_SERE_SERV_DEBT E WHERE SESE.ID = E.SERE_SERV_ID AND NVL(E.IS_CANCEL,0) = 0) ");
                    sb.Append(" AND SESE.VIR_TOTAL_PATIENT_PRICE > 0 ");
                    sb.Append(" AND SESE.SERVICE_REQ_ID IS NOT NULL ");
                    sb.Append(" AND NVL(SESE.IS_DELETE,0) = 0 ");
                    sb.Append(" AND %IN_CLAUSE% ");

                    Dictionary<string, object> ps = new Dictionary<string, object>();
                    SqlBind.AddP(ps, treatmentFee.ID); //:param1 dung truoc %IN_CLAUSE%, DAO bind theo vi tri => AddP truoc roi moi AddIn
                    string sql = sb.ToString().Replace("%IN_CLAUSE%", SqlBind.AddIn(ps, "SESE.ID", sereServId));

                    sereServ = DAOWorker.SqlDAO.GetSql<HIS_SERE_SERV>(sql, ps);

                    if (!IsNotNullOrEmpty(sereServ) || sereServ.Count != hisSeseTransReq.Count)
                    {
                        Inventec.Common.Logging.LogSystem.Error("Có sai khác giữa chi tiết yêu cầu thanh toán và chi tiết dịch vụ. HIS_TRANS_REQ.ID: " + raw.ID);
                        result = new QrPaymentVPBankResultTDO(VPBTransactionStatus.VALIDATION_ERROR.ToCodeString(), VPBTransactionStatus.VALIDATION_ERROR.ToDescriptionString(), tdo.ourReference);
                        return false;
                    }

                    foreach (var sst in hisSeseTransReq)
                    {
                        HIS_SERE_SERV ss = sereServ.FirstOrDefault(o => o.ID == sst.SERE_SERV_ID);
                        if (!IsNotNull(ss) || Math.Abs(sst.PRICE - (ss.VIR_TOTAL_PATIENT_PRICE ?? 0)) > Constant.BANK_PRICE_DIFFERENCE)
                        {
                            Inventec.Common.Logging.LogSystem.Error(string.Format("Có sai khác giữa chi tiết giao dịch và dịch vụ. HIS_SESE_TRANS_REQ.ID:{0}, PRICE:{1}, VIR_TOTAL_PATIENT_PRICE:{2}", sst.ID, sst.PRICE, ss.VIR_TOTAL_PATIENT_PRICE));
                            result = new QrPaymentVPBankResultTDO(VPBTransactionStatus.VALIDATION_ERROR.ToCodeString(), VPBTransactionStatus.VALIDATION_ERROR.ToDescriptionString(), tdo.ourReference);
                            valid = false;
                            break;
                        }
                    }
                }
                else if (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_DEPOSIT)
                {
                    HisDepositReqFilterQuery filter = new HisDepositReqFilterQuery();
                    filter.TRANS_REQ_ID = raw.ID;
                    List<HIS_DEPOSIT_REQ> depositReqs = new HisDepositReqGet().Get(filter);
                    if (!IsNotNullOrEmpty(depositReqs) || depositReqs.Count != 1)
                    {
                        Inventec.Common.Logging.LogSystem.Error("Không tim được yêu cầu tạm ứng hoặc có nhiều hơn 1 yêu cầu tạm ứng theo HIS_TRANS_REQ.ID: " + raw.ID);
                        result = new QrPaymentVPBankResultTDO(VPBTransactionStatus.VALIDATION_ERROR.ToCodeString(), VPBTransactionStatus.VALIDATION_ERROR.ToDescriptionString(), tdo.ourReference);
                        return false;
                    }

                    depositReq = depositReqs.First();
                    if (!IsNotNull(depositReq) || depositReq.DEPOSIT_ID.HasValue || Math.Abs(depositReq.AMOUNT - raw.AMOUNT) > Constant.BANK_PRICE_DIFFERENCE)
                    {
                        Inventec.Common.Logging.LogSystem.Error(string.Format("Yêu cầu tạm ứng đã đóng tiền hoặc sai số tiền tạm ứng. HIS_TRANS_REQ.ID: {0}, DEPOSIT_AMOUNT: {1},REQ_AMOUNT: {2} ", raw.ID, depositReq.AMOUNT, raw.AMOUNT));
                        result = new QrPaymentVPBankResultTDO(VPBTransactionStatus.INVALID_AMOUNT.ToCodeString(), VPBTransactionStatus.INVALID_AMOUNT.ToDescriptionString(), tdo.ourReference);
                        valid = false;
                    }
                }
                else if (treatmentFee != null && raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TREATMENT)
                {
                    decimal? unpaid = new HisTreatmentGet().GetUnpaid(treatmentFee);
                    if (!unpaid.HasValue)
                    {
                        result = new QrPaymentVPBankResultTDO(VPBTransactionStatus.VALIDATION_ERROR.ToCodeString(), VPBTransactionStatus.VALIDATION_ERROR.ToDescriptionString(), tdo.ourReference);
                        Inventec.Common.Logging.LogSystem.Warn("Loi du lieu");
                        return false;
                    }

                    if (Math.Abs(unpaid.Value - raw.AMOUNT) > Constant.BANK_PRICE_DIFFERENCE)
                    {
                        result = new QrPaymentVPBankResultTDO(VPBTransactionStatus.INVALID_AMOUNT.ToCodeString(), VPBTransactionStatus.INVALID_AMOUNT.ToDescriptionString(), tdo.ourReference);
                        Inventec.Common.Logging.LogSystem.Warn(string.Format("Số tiền còn lại không khớp với yêu cầu thanh toán. unpaid:{0}, HIS_TRANS_REQ.AMOUNT ", unpaid, raw.AMOUNT));
                        return false;
                    }

                    //thanh toán ra viện nên lấy tất cả dịch vụ chưa thanh toán.
                    StringBuilder sb = new StringBuilder();
                    sb.Append("SELECT * FROM HIS_SERE_SERV SESE WHERE SESE.TDL_TREATMENT_ID = :param1");
                    sb.Append(" AND NOT EXISTS (SELECT 1 FROM HIS_SERE_SERV_BILL B WHERE SESE.ID = B.SERE_SERV_ID AND NVL(B.IS_CANCEL,0) = 0) ");
                    sb.Append(" AND SESE.SERVICE_REQ_ID IS NOT NULL ");
                    sb.Append(" AND NVL(SESE.IS_DELETE,0) = 0 "); ;
                    if (!HisTransactionCFG.IS_ALLOW_TO_CREATE_NO_PRICE_TRANSACTION)
                    {
                        sb.Append(" AND NVL(SESE.VIR_TOTAL_PATIENT_PRICE,0) > 0 ");
                    }
                    sereServ = DAOWorker.SqlDAO.GetSql<HIS_SERE_SERV>(sb.ToString(), treatmentFee.ID);
                }
            }
            catch (Exception ex)
            {
                result = new QrPaymentVPBankResultTDO(VPBTransactionStatus.EXCEPTION.ToCodeString(), VPBTransactionStatus.EXCEPTION.ToDescriptionString(), tdo.ourReference);
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                valid = false;
            }
            return valid;
        }
    }
}
