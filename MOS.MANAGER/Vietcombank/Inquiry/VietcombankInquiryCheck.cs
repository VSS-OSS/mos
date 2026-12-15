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
using MOS.MANAGER.HisSeseTransReq;
using MOS.MANAGER.HisTransReq;
using MOS.MANAGER.HisTransReq.QrPayment;
using MOS.MANAGER.HisTreatment;
using MOS.SDO;
using MOS.TDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MOS.MANAGER.Vietcombank.Inquiry
{
    class VietcombankInquiryCheck : BusinessBase
    {
        public VietcombankInquiryCheck()
            : base()
        {

        }

        public VietcombankInquiryCheck(CommonParam param)
            : base(param)
        {

        }

        internal bool VerifyRequireField(VietcombankInquiryTDO tdo, ref VietcombankContextResultTDO context)
        {
            bool valid = true;
            try
            {
                if (tdo == null) throw new ArgumentNullException("tdo");
                if (!IsNotNull(tdo.context)) throw new ArgumentNullException("tdo.context");
                if (String.IsNullOrWhiteSpace(tdo.context.channelId)) throw new ArgumentNullException("tdo.context.channelId");
                if (String.IsNullOrWhiteSpace(tdo.context.channelRefNumber)) throw new ArgumentNullException("tdo.context.channelRefNumber");
                if (String.IsNullOrWhiteSpace(tdo.context.requestDateTime)) throw new ArgumentNullException("tdo.context.providerId");
                if (!IsNotNull(tdo.payload)) throw new ArgumentNullException("tdo.data");
                if (String.IsNullOrWhiteSpace(tdo.payload.customerCode)) throw new ArgumentNullException("tdo.payload.customerCode");
                if (String.IsNullOrWhiteSpace(tdo.payload.providerId)) throw new ArgumentNullException("tdo.payload.providerId");
                if (String.IsNullOrWhiteSpace(tdo.payload.serviceId)) throw new ArgumentNullException("tdo.payload.serviceId");
            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                LogSystem.Warn(ex);
                valid = false;
                context = new VietcombankContextResultTDO((int)VCBTransactionStatus.MISSING_FIELD, VCBTransactionStatus.MISSING_FIELD.ToString());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
                context = new VietcombankContextResultTDO( (int)VCBTransactionStatus.EXCEPTION, VCBTransactionStatus.EXCEPTION.ToString());
            }
            return valid;
        }

        internal bool VerifySignature(VietcombankInquiryTDO tdo, ref VietcombankContextResultTDO context)
        {
            bool valid = true;
            try
            {
                List<string> lstSignData = new List<string>() { tdo.context.channelId, tdo.context.channelRefNumber };
                string signData = string.Join("|", lstSignData); 
                if (!BankUtil.VCBVerifyMessageSHA256(BankUtil.VCBSecretKey, signData, tdo.signature))
                {
                    Inventec.Common.Logging.LogSystem.Error("Signature khong dung");
                    context = new VietcombankContextResultTDO((int)VCBTransactionStatus.INVALID_SIGNATURE, VCBTransactionStatus.INVALID_SIGNATURE.ToString());
                    Inventec.Common.Logging.LogSystem.Error("Signature khong dung");
                    Inventec.Common.Logging.LogSystem.Error("Data sign: " + signData);
                    Inventec.Common.Logging.LogSystem.Error("Signature bank: " + tdo.signature);
                    return false;
                }
            }
            catch (Exception ex)
            {
                context = new VietcombankContextResultTDO((int)VCBTransactionStatus.EXCEPTION, VCBTransactionStatus.EXCEPTION.ToString()); 
                LogSystem.Error(ex);
                param.HasException = true;
            }
            return valid;
        }

        internal bool VerifyConfig(VietcombankInquiryTDO tdo, ref VietcombankContextResultTDO context)
        {
            bool valid = true;
            try
            {
                if (string.IsNullOrWhiteSpace(BankUtil.VCBBaseURI) || string.IsNullOrWhiteSpace(BankUtil.VCBClientId) || string.IsNullOrWhiteSpace(BankUtil.VCBClientSecret) || string.IsNullOrWhiteSpace(BankUtil.VCBMOSSecretKey) || string.IsNullOrWhiteSpace(BankUtil.VCBSecretKey))
                {
                    Inventec.Common.Logging.LogSystem.Error("Thiếu thông tin cấu hình kết nối ngân hàng");
                    context = new VietcombankContextResultTDO((int)VCBTransactionStatus.TIMEOUT, VCBTransactionStatus.TIMEOUT.ToString()); 
                    return false;
                }
            }
            catch (ArgumentNullException ex)
            {
                context = new VietcombankContextResultTDO((int)VCBTransactionStatus.EXCEPTION, VCBTransactionStatus.EXCEPTION.ToString()); 
                Inventec.Common.Logging.LogSystem.Warn(ex);
                return false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                context = new VietcombankContextResultTDO((int)VCBTransactionStatus.EXCEPTION, VCBTransactionStatus.EXCEPTION.ToString()); 
                return false;
            }
            return valid;
        }

        internal bool VerifyTransReq(VietcombankInquiryTDO tdo, ref HIS_TRANS_REQ transReq, ref VietcombankContextResultTDO context)
        {
            bool valid = true;
            try
            {
                if (tdo.payload.customerCode.Length >= 12)
                {
                    string transReqCode = tdo.payload.customerCode.Substring(tdo.payload.customerCode.Length - 12, 12).ToString();
                    transReq = new HisTransReqGet().GetByCode(transReqCode);
                    if (!IsNotNull(transReq))
                    {
                        Inventec.Common.Logging.LogSystem.Error("Khong lay duoc thong tin giao dich: " + transReqCode);
                        context = new VietcombankContextResultTDO((int)VCBTransactionStatus.INVALID_USER, VCBTransactionStatus.INVALID_USER.ToString()); 
                        return false;
                    }
                    else if (transReq.TRANS_REQ_STT_ID.Value == BankUtil.TRANS_REQ_STT_ID_SUCCESS)
                    {
                        Inventec.Common.Logging.LogSystem.Error("Giao dich da duoc thanh toan: " + transReqCode);
                        context = new VietcombankContextResultTDO((int)VCBTransactionStatus.PAID, VCBTransactionStatus.PAID.ToString());
                        return false;
                    }
                    else if (transReq.TRANS_REQ_STT_ID.Value != BankUtil.TRANS_REQ_STT_ID_REQUEST)
                    {
                        Inventec.Common.Logging.LogSystem.Error("Giao dich khong o trang thai yeu cau: " + transReqCode + ", TRANS_REQ_STT_ID: " + transReq.TRANS_REQ_STT_ID);
                        context = new VietcombankContextResultTDO((int)VCBTransactionStatus.INVALID_USER, VCBTransactionStatus.INVALID_USER.ToString()); 
                        return false;
                    }
                    else if ((!String.IsNullOrWhiteSpace(transReq.BANK) && transReq.BANK != BankUtil.BANK_VCB_STR))
                    {
                        Inventec.Common.Logging.LogSystem.Error("Giao dich khong phai ngan hang Vietinbank: " + transReq.BANK);
                        context = new VietcombankContextResultTDO((int)VCBTransactionStatus.INVALID_USER, VCBTransactionStatus.TIMEOUT.ToString()); 
                        return false;
                    }
                    else if (transReq.QR_TIME == null)
                    {
                        Inventec.Common.Logging.LogSystem.Error("Giao dich khong co thong tin thoi gian tao QR");
                        context = new VietcombankContextResultTDO((int)VCBTransactionStatus.VALIDATION_ERROR, VCBTransactionStatus.VALIDATION_ERROR.ToString()); 
                        return false;
                    }
                }
                else
                {
                    Inventec.Common.Logging.LogSystem.Error("Thong tin data.custCode khong dung, do dai duoi 12 ky tu: " + tdo.payload.customerCode);
                    context = new VietcombankContextResultTDO((int)VCBTransactionStatus.VALIDATION_ERROR, VCBTransactionStatus.VALIDATION_ERROR.ToString()); 
                    return false;
                }
            }
            catch (ArgumentNullException ex)
            {
                Inventec.Common.Logging.LogSystem.Error("Co loi xay ra: " + ex);
                context = new VietcombankContextResultTDO((int)VCBTransactionStatus.EXCEPTION, VCBTransactionStatus.EXCEPTION.ToString()); 
                return false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error("Co loi exception xay ra: " + ex);
                context = new VietcombankContextResultTDO((int)VCBTransactionStatus.EXCEPTION, VCBTransactionStatus.EXCEPTION.ToString()); 
                return false;
            }
            return valid;
        }

        internal bool VerifyTreatment( HIS_TRANS_REQ transReq, ref V_HIS_TREATMENT_FEE_1 fee, ref VietcombankContextResultTDO context)
        {
            bool valid = true;
            try
            {
                fee = new HisTreatmentGet(param).GetFeeView1ById(transReq.TREATMENT_ID.Value);
                //Kiểm tra Hồ sơ đã khóa viện phí hay chưa
                if (fee.IS_ACTIVE != Constant.IS_TRUE && fee.IS_LOCK_HEIN == Constant.IS_TRUE && transReq.TRANS_REQ_TYPE != IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TREATMENT)
                {
                    context = new VietcombankContextResultTDO((int)VCBTransactionStatus.PAID, VCBTransactionStatus.PAID.ToString()); 
                    Inventec.Common.Logging.LogSystem.Info("Ho so da khoa vien phi");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error("Co loi exception xay ra: " + ex);
                context = new VietcombankContextResultTDO((int)VCBTransactionStatus.VALIDATION_ERROR, VCBTransactionStatus.VALIDATION_ERROR.ToString()); 
                return false;
            }
            return valid;
        }

        internal bool VerifySeseTransReq(HIS_TRANS_REQ raw, ref List<HIS_SESE_TRANS_REQ> hisSeseTransReq, ref VietcombankContextResultTDO context)
        {
            bool valid = true;
            try
            {
                if (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE || raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE_REQ)
                {
                    hisSeseTransReq = new HisSeseTransReqGet().GetByTransReqId(raw.ID);
                }
                if (IsNotNullOrEmpty(hisSeseTransReq))
                {
                    List<long> sereServId = hisSeseTransReq.Select(s => s.SERE_SERV_ID).ToList();

                    StringBuilder sb = new StringBuilder();
                    sb.Append("SELECT * FROM HIS_SERE_SERV SESE WHERE");
                    sb.Append(" (EXISTS (SELECT 1 FROM HIS_SERE_SERV_BILL B WHERE SESE.ID = B.SERE_SERV_ID AND NVL(B.IS_CANCEL,0) = 0) ");
                    sb.Append(" OR EXISTS (SELECT 1 FROM HIS_SERE_SERV_DEPOSIT C WHERE SESE.ID = C.SERE_SERV_ID AND NVL(C.IS_CANCEL,0) = 0 ");
                    sb.Append(" AND NOT EXISTS (SELECT 1 FROM HIS_SESE_DEPO_REPAY D WHERE D.SERE_SERV_DEPOSIT_ID = C.ID AND NVL(D.IS_CANCEL,0) = 0))) ");
                    sb.Append(" AND %IN_CLAUSE% ");

                    Dictionary<string, object> ps = new Dictionary<string, object>();
                    string sql = sb.ToString().Replace("%IN_CLAUSE%", SqlBind.AddIn(ps, "SESE.ID", sereServId));

                    List<HIS_SERE_SERV> ss = DAOWorker.SqlDAO.GetSql<HIS_SERE_SERV>(sql, ps);
                    if (IsNotNullOrEmpty(ss))
                    {
                        context = new VietcombankContextResultTDO((int)VCBTransactionStatus.DUPLICATE_TRANSACTION, VCBTransactionStatus.DUPLICATE_TRANSACTION.ToString()); 
                        List<long> ssId = ss.Select(s => s.ID).ToList();
                        Inventec.Common.Logging.LogSystem.Error("Tồn tại dịch vụ đã được thanh toán. HIS_SERE_SERV.ID: " + string.Join(", ", ssId));
                        valid = false;
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error("Co loi exception xay ra: " + ex);
                context = new VietcombankContextResultTDO((int)VCBTransactionStatus.VALIDATION_ERROR, VCBTransactionStatus.VALIDATION_ERROR.ToString());
                param.HasException = true;
                return false;
            }
            return valid;
        }

        internal bool VerifyAmount(V_HIS_TREATMENT_FEE_1 treatmentFee, HIS_TRANS_REQ raw, List<HIS_SESE_TRANS_REQ> hisSeseTransReq, ref VietcombankContextResultTDO context)
        {
            bool valid = true;
            try
            {
                if (treatmentFee != null && (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE || raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE_REQ))
                {
                    if (!IsNotNullOrEmpty(hisSeseTransReq))
                    {
                        context = new VietcombankContextResultTDO((int)VCBTransactionStatus.VALIDATION_ERROR, VCBTransactionStatus.VALIDATION_ERROR.ToString()); 
                        Inventec.Common.Logging.LogSystem.Error("Không có chi tiết giao dịch");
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

                    //DAO bind theo vi tri: :param1 (TDL_TREATMENT_ID) dung truoc IN-list
                    Dictionary<string, object> ps = new Dictionary<string, object>();
                    SqlBind.AddP(ps, treatmentFee.ID);
                    string sql = sb.ToString().Replace("%IN_CLAUSE%", SqlBind.AddIn(ps, "SESE.ID", sereServId));

                    List<HIS_SERE_SERV> sereServ = DAOWorker.SqlDAO.GetSql<HIS_SERE_SERV>(sql, ps);

                    if (!IsNotNullOrEmpty(sereServ) || sereServ.Count != hisSeseTransReq.Count)
                    {
                        Inventec.Common.Logging.LogSystem.Error("Có sai khác giữa chi tiết yêu cầu thanh toán và chi tiết dịch vụ. HIS_TRANS_REQ.ID: " + raw.ID);
                        context = new VietcombankContextResultTDO((int)VCBTransactionStatus.VALIDATION_ERROR, VCBTransactionStatus.VALIDATION_ERROR.ToString()); 
                        return false;
                    }

                    foreach (var sst in hisSeseTransReq)
                    {
                        HIS_SERE_SERV ss = sereServ.FirstOrDefault(o => o.ID == sst.SERE_SERV_ID);
                        if (!IsNotNull(ss) || Math.Abs(sst.PRICE - (ss.VIR_TOTAL_PATIENT_PRICE ?? 0)) > Constant.BANK_PRICE_DIFFERENCE)
                        {
                            context = new VietcombankContextResultTDO((int)VCBTransactionStatus.VALIDATION_ERROR, VCBTransactionStatus.VALIDATION_ERROR.ToString()); 
                            Inventec.Common.Logging.LogSystem.Error(string.Format("Có sai khác giữa chi tiết giao dịch và dịch vụ. HIS_SESE_TRANS_REQ.ID:{0}, PRICE:{1}, VIR_TOTAL_PATIENT_PRICE:{2}", sst.ID, sst.PRICE, ss.VIR_TOTAL_PATIENT_PRICE));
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
                        context = new VietcombankContextResultTDO((int)VCBTransactionStatus.VALIDATION_ERROR, VCBTransactionStatus.VALIDATION_ERROR.ToString()); 
                        Inventec.Common.Logging.LogSystem.Error("Không tim được yêu cầu tạm ứng hoặc có nhiều hơn 1 yêu cầu tạm ứng theo HIS_TRANS_REQ.ID: " + raw.ID);
                        return false;
                    }

                    HIS_DEPOSIT_REQ depositReq = depositReqs.First();
                    if (!IsNotNull(depositReq) || depositReq.DEPOSIT_ID.HasValue || Math.Abs(depositReq.AMOUNT - raw.AMOUNT) > Constant.BANK_PRICE_DIFFERENCE)
                    {
                        context = new VietcombankContextResultTDO((int)VCBTransactionStatus.INVALID_AMOUNT, VCBTransactionStatus.INVALID_AMOUNT.ToString()); 
                        Inventec.Common.Logging.LogSystem.Error(string.Format("Yêu cầu tạm ứng đã đóng tiền hoặc sai số tiền tạm ứng. HIS_TRANS_REQ.ID: {0}, DEPOSIT_AMOUNT: {1},REQ_AMOUNT: {2} ", raw.ID, depositReq.AMOUNT, raw.AMOUNT));
                        valid = false;
                    }
                }
                else if (treatmentFee != null && raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TREATMENT)
                {
                    decimal? unpaid = new HisTreatmentGet().GetUnpaid(treatmentFee);
                    if (!unpaid.HasValue)
                    {
                        context = new VietcombankContextResultTDO((int)VCBTransactionStatus.VALIDATION_ERROR, VCBTransactionStatus.VALIDATION_ERROR.ToString()); 
                        Inventec.Common.Logging.LogSystem.Warn("Loi du lieu");
                        return false;
                    }

                    if (Math.Abs(unpaid.Value - raw.AMOUNT) > Constant.BANK_PRICE_DIFFERENCE)
                    {
                        context = new VietcombankContextResultTDO((int)VCBTransactionStatus.INVALID_AMOUNT, VCBTransactionStatus.INVALID_AMOUNT.ToString()); 
                        Inventec.Common.Logging.LogSystem.Warn(string.Format("Số tiền còn lại không khớp với yêu cầu thanh toán. unpaid:{0}, HIS_TRANS_REQ.AMOUNT ", unpaid, raw.AMOUNT));
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                context = new VietcombankContextResultTDO((int)VCBTransactionStatus.EXCEPTION, VCBTransactionStatus.EXCEPTION.ToString()); 
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                valid = false;
            }
            return valid;
        }

    }
}
