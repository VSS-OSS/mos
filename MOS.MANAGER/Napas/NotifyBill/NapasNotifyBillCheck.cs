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
using MOS.MANAGER.HisTreatment;
using MOS.MANAGER.KioskRegister;
using MOS.SDO;
using MOS.TDO;
using MOS.UTILITY;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MOS.MANAGER.Napas.NotifyBill
{
    class NapasNotifyBillCheck : BusinessBase
    {
        public NapasNotifyBillCheck()
            : base()
        {

        }

        public NapasNotifyBillCheck(CommonParam param)
            : base(param)
        {

        }

        internal bool VerifyRequireField(NapasNotificationRequestTDO tdo, ref string messageCode, ref string messageName)
        {
            bool valid = true;
            try
            {
                if (tdo == null) throw new ArgumentNullException("tdo");
                if (tdo.payload == null) throw new ArgumentNullException("tdo.Payload");
                if (String.IsNullOrWhiteSpace(tdo.payload.caseId)) throw new ArgumentNullException("tdo.payload.caseId");
                if (String.IsNullOrWhiteSpace(tdo.payload.creationDateTime)) throw new ArgumentNullException("tdo.payload.creationDateTime");
                if (String.IsNullOrWhiteSpace(tdo.payload.id)) throw new ArgumentNullException("tdo.payload.transId");
                if (String.IsNullOrWhiteSpace(tdo.payload.transDateTime)) throw new ArgumentNullException("tdo.payload.transTime");
                if (String.IsNullOrWhiteSpace(tdo.payload.amount)) throw new ArgumentNullException("tdo.payload.amount");
                if (String.IsNullOrWhiteSpace(tdo.payload.issueBank)) throw new ArgumentNullException("tdo.payload.issueBank");
                if (String.IsNullOrWhiteSpace(tdo.payload.status)) throw new ArgumentNullException("tdo.payload.status");
                if (String.IsNullOrWhiteSpace(tdo.payload.sourceAccount)) throw new ArgumentNullException("tdo.payload.sourceAccount");
                if (String.IsNullOrWhiteSpace(tdo.payload.systemTrace)) throw new ArgumentNullException("tdo.payload.signature");
                if (tdo.header == null) throw new ArgumentNullException("tdo.header");
                if (String.IsNullOrWhiteSpace(tdo.header.MessageIdentifier)) throw new ArgumentNullException("tdo.header.messageIdentifier");
                if (String.IsNullOrWhiteSpace(tdo.header.CreationDateTime)) throw new ArgumentNullException("tdo.header.creationDateTime");
                if (String.IsNullOrWhiteSpace(tdo.header.SenderReference)) throw new ArgumentNullException("tdo.header.SenderReference");
                if (String.IsNullOrWhiteSpace(tdo.header.SenderId)) throw new ArgumentNullException("tdo.header.SenderId");
                if (String.IsNullOrWhiteSpace(tdo.header.ReceiverId)) throw new ArgumentNullException("tdo.header.ReceiverId");
                if (String.IsNullOrWhiteSpace(tdo.header.Signature)) throw new ArgumentNullException("tdo.header.Signature");
            }
            catch (ArgumentNullException ex)
            {
                LogSystem.Warn(ex);
                valid = false;
                messageCode = KioskStatusCode.GetCode(KioskStatus.TIMEOUT_EXCEPTION);
                messageName = "Thieu thong tin bat buoc"; 
                return false;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
                messageCode = KioskStatusCode.GetCode(KioskStatus.TIMEOUT_EXCEPTION);
                messageName = KioskStatusCode.GetEnumDescription(KioskStatus.TIMEOUT_EXCEPTION); 
                return false;
            }
            return valid;
        }

        internal bool VerifyConfig( ref string messageCode, ref string messageName)
        {
            bool valid = true;
            try
            {
                if (string.IsNullOrWhiteSpace(BankUtil.NapasPublicCertPath))
                {
                    Inventec.Common.Logging.LogSystem.Error("Thiếu thông tin cấu hình kết nối ngân hàng");
                    messageCode = KioskStatusCode.GetCode(KioskStatus.TIMEOUT_EXCEPTION);
                    messageName = "Thieu thong cau hinh ket noi ngan hang";
                    return false;
                }
            }
            catch (ArgumentNullException ex)
            {
                messageCode = KioskStatusCode.GetCode(KioskStatus.TIMEOUT_EXCEPTION);
                messageName = KioskStatusCode.GetEnumDescription(KioskStatus.TIMEOUT_EXCEPTION); Inventec.Common.Logging.LogSystem.Warn(ex);
                return false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                messageCode = KioskStatusCode.GetCode(KioskStatus.TIMEOUT_EXCEPTION);
                messageName = KioskStatusCode.GetEnumDescription(KioskStatus.TIMEOUT_EXCEPTION); 
                return false;
            }
            return valid;
        }

        internal bool VerifySignature(NapasNotificationRequestTDO tdo, ref string messageCode, ref string messageName)
        {
            bool valid = true;
            try
            {
                string signData = JsonConvert.SerializeObject(tdo.payload);
                if (!Crypto.Verify(tdo.header.Signature, signData, BankUtil.NapasPublicCertPath, BankUtil.NAPAS_HASH_ALG))
                {
                    messageCode = KioskStatusCode.GetCode(KioskStatus.TIMEOUT_EXCEPTION);
                    messageName = "Signature khong hop le"; 

                    Inventec.Common.Logging.LogSystem.Error("Signature khong hop le");
                    Inventec.Common.Logging.LogSystem.Error("Signature bank: " + tdo.header.Signature);
                    Inventec.Common.Logging.LogSystem.Error("Data sign: " + signData);
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                Inventec.Common.Logging.LogSystem.Error("Co loi exception xay ra: " + ex);
                messageCode = KioskStatusCode.GetCode(KioskStatus.TIMEOUT_EXCEPTION);
                messageName = KioskStatusCode.GetEnumDescription(KioskStatus.TIMEOUT_EXCEPTION); 
                return false;
            }
            return valid;
        }

        internal bool VerifyTransReq(NapasNotificationRequestTDO tdo, ref HIS_TRANS_REQ transReq, ref string messageCode, ref string messageName)
        {
            bool valid = true;
            try
            {
                if (tdo.payload.id.Length == 19 )
                {
                    string sub = tdo.payload.id.Substring(tdo.payload.id.Length - 7, 7).ToString();
                    string transReqCode = HIS.ERXConnect.ERXCode.Decode(sub).ToString().PadLeft(12, '0');
                    transReq = new HisTransReqGet().GetByCode(transReqCode);
                    if (!IsNotNull(transReq))
                    {
                        Inventec.Common.Logging.LogSystem.Error("Khong lay duoc thong tin giao dich: " + transReqCode);
                        messageCode = KioskStatusCode.GetCode(KioskStatus.TRANS_REQ_MISSING);
                        messageName = KioskStatusCode.GetEnumDescription(KioskStatus.TRANS_REQ_MISSING);
                        return false;
                    }
                    else if (transReq.TRANS_REQ_STT_ID.Value == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FINISHED)
                    {
                        Inventec.Common.Logging.LogSystem.Error("Giao dich da duoc cap nhat thanh cong: " + transReqCode);
                        messageCode = KioskStatusCode.GetCode(KioskStatus.PAID);
                        messageName = KioskStatusCode.GetEnumDescription(KioskStatus.PAID);
                        return false;
                    }
                    else if (transReq.TRANS_REQ_STT_ID.Value == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED || transReq.TRANS_REQ_STT_ID.Value == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__CANCEL)
                    {
                        Inventec.Common.Logging.LogSystem.Error("Giao dich da that bai/bi huy: " + transReqCode);
                        messageCode = KioskStatusCode.GetCode(KioskStatus.PAID);
                        messageName = "Giao dịch đã thất bại/bị hủy"; 
                        return false;
                    }
                    else if ((!String.IsNullOrWhiteSpace(transReq.BANK) && transReq.BANK != BankUtil.BANK_NAPAS_STR))
                    {
                        Inventec.Common.Logging.LogSystem.Error("Giao dich khong phai NAPAS: " + transReq.BANK);
                        messageCode = BankUtil.STATUS_CODE_FAIL;
                        messageName = "Giao dich khong phai NAPAS"; 
                        return false;
                    }
                }
                else
                {
                    Inventec.Common.Logging.LogSystem.Error("Thong tin data.custCode khong dung, do dai duoi 12 ky tu: " + tdo.payload.id);
                    messageCode = BankUtil.STATUS_CODE_FAIL;
                    messageName = "Thong tin data.id khong dung, do dai duoi 19 ky tu"; 
                    return false;
                }

            }
            catch (ArgumentNullException ex)
            {
                Inventec.Common.Logging.LogSystem.Error("Co loi exception xay ra: " + ex);
                messageCode = KioskStatusCode.GetCode(KioskStatus.TIMEOUT_EXCEPTION);
                messageName = KioskStatusCode.GetEnumDescription(KioskStatus.TIMEOUT_EXCEPTION);
                return false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error("Co loi exception xay ra: " + ex);
                messageCode = KioskStatusCode.GetCode(KioskStatus.TIMEOUT_EXCEPTION);
                messageName = KioskStatusCode.GetEnumDescription(KioskStatus.TIMEOUT_EXCEPTION); 
                return false;
            }
            return valid;
        }

        internal bool VerifyTreatment(HIS_TRANS_REQ transReq, ref string messageCode, ref string messageName)
        {
            bool valid = true;
            try
            {
                V_HIS_TREATMENT_FEE_1 fee = new HisTreatmentGet(param).GetFeeView1ById(transReq.TREATMENT_ID.Value);
                //Kiểm tra Hồ sơ đã khóa viện phí hay chưa
                if (fee.IS_ACTIVE != Constant.IS_TRUE && fee.IS_LOCK_HEIN == Constant.IS_TRUE && transReq.TRANS_REQ_TYPE != IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TREATMENT)
                {
                    messageCode = BankUtil.STATUS_CODE_FAIL;
                    messageName = "Ho so da khoa vien phi";
                    Inventec.Common.Logging.LogSystem.Info("Ho so da khoa vien phi");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error("Co loi exception xay ra: " + ex);
                messageCode = KioskStatusCode.GetCode(KioskStatus.TIMEOUT_EXCEPTION);
                messageName = KioskStatusCode.GetEnumDescription(KioskStatus.TIMEOUT_EXCEPTION); 
                return false;
            }
            return valid;
        }

        internal bool CheckSeseTransReq(List<HIS_SESE_TRANS_REQ> hisSeseTransReq)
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

                    Dictionary<string, object> ps = new Dictionary<string, object>();
                    string sql = sb.ToString().Replace("%IN_CLAUSE%", SqlBind.AddIn(ps, "SESE.ID", sereServId));

                    List<HIS_SERE_SERV> ss = DAOWorker.SqlDAO.GetSql<HIS_SERE_SERV>(sql, ps);
                    if (IsNotNullOrEmpty(ss))
                    {
                        List<long> ssId = ss.Select(s => s.ID).ToList();
                        Inventec.Common.Logging.LogSystem.Error("Tồn tại dịch vụ đã được thanh toán. HIS_SERE_SERV.ID: " + string.Join(", ", ssId));
                        valid = false;
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                valid = false;
            }
            return valid;
        }

        internal bool CheckAmount(V_HIS_TREATMENT_FEE_1 treatmentFee, HIS_TRANS_REQ raw, List<HIS_SESE_TRANS_REQ> hisSeseTransReq, ref List<HIS_SERE_SERV> sereServ, ref HIS_DEPOSIT_REQ depositReq)
        {
            bool valid = true;
            try
            {
                if (treatmentFee != null && (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE || raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE_REQ))
                {
                    if (!IsNotNullOrEmpty(hisSeseTransReq))
                    {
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

                    sereServ = DAOWorker.SqlDAO.GetSql<HIS_SERE_SERV>(sql, ps);

                    if (!IsNotNullOrEmpty(sereServ) || sereServ.Count != hisSeseTransReq.Count)
                    {
                        Inventec.Common.Logging.LogSystem.Error("Có sai khác giữa chi tiết yêu cầu thanh toán và chi tiết dịch vụ. HIS_TRANS_REQ.ID: " + raw.ID);
                        return false;
                    }

                    foreach (var sst in hisSeseTransReq)
                    {
                        HIS_SERE_SERV ss = sereServ.FirstOrDefault(o => o.ID == sst.SERE_SERV_ID);
                        if (!IsNotNull(ss) || Math.Abs(sst.PRICE - (ss.VIR_TOTAL_PATIENT_PRICE ?? 0)) > Constant.BANK_PRICE_DIFFERENCE)
                        {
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
                        Inventec.Common.Logging.LogSystem.Error("Không tim được yêu cầu tạm ứng hoặc có nhiều hơn 1 yêu cầu tạm ứng theo HIS_TRANS_REQ.ID: " + raw.ID);
                        return false;
                    }

                    depositReq = depositReqs.First();
                    if (!IsNotNull(depositReq) || depositReq.DEPOSIT_ID.HasValue || Math.Abs(depositReq.AMOUNT - raw.AMOUNT) > Constant.BANK_PRICE_DIFFERENCE)
                    {
                        Inventec.Common.Logging.LogSystem.Error(string.Format("Yêu cầu tạm ứng đã đóng tiền hoặc sai số tiền tạm ứng. HIS_TRANS_REQ.ID: {0}, DEPOSIT_AMOUNT: {1},REQ_AMOUNT: {2} ", raw.ID, depositReq.AMOUNT, raw.AMOUNT));
                        valid = false;
                    }
                }
                else if (treatmentFee != null && raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TREATMENT)
                {
                    decimal? unpaid = new HisTreatmentGet().GetUnpaid(treatmentFee);
                    if (!unpaid.HasValue)
                    {
                        Inventec.Common.Logging.LogSystem.Warn("Loi du lieu");
                        return false;
                    }

                    if (Math.Abs(unpaid.Value - raw.AMOUNT) > Constant.BANK_PRICE_DIFFERENCE)
                    {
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
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                valid = false;
            }
            return valid;
        }
    }
}
