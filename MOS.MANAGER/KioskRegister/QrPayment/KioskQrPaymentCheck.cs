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
using MOS.SDO;
using MOS.TDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MOS.MANAGER.KioskRegister
{
    class KioskQrPaymentCheck : BusinessBase
    {
        public KioskQrPaymentCheck()
            : base()
        {

        }

        public KioskQrPaymentCheck(CommonParam param)
            : base(param)
        {

        }

        internal bool VerifyTransReq(KIOSK_QRPAYMENT tdo, ref HIS_TRANS_REQ transReq, ref string messageCode, ref string messageName)
        {
            bool valid = true;
            try
            {
                transReq = new HisTransReqGet().GetByCode(tdo.SO_PHIEU);
                if (!IsNotNull(transReq))
                {
                    Inventec.Common.Logging.LogSystem.Error("Khong lay duoc thong tin giao dich: " + tdo.SO_PHIEU);
                    messageCode = KioskStatusCode.GetCode(KioskStatus.TRANS_REQ_MISSING);
                    messageName = KioskStatusCode.GetEnumDescription(KioskStatus.TRANS_REQ_MISSING);
                    return false;
                }
                else if (transReq.TRANS_REQ_STT_ID.Value == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FINISHED)
                {
                    Inventec.Common.Logging.LogSystem.Error("Giao dich da duoc cap nhat thanh cong: " + tdo.SO_PHIEU);
                    messageCode = KioskStatusCode.GetCode(KioskStatus.PAID);
                    messageName = KioskStatusCode.GetEnumDescription(KioskStatus.PAID);
                    return false;
                }
                else if (transReq.TRANS_REQ_STT_ID.Value == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED || transReq.TRANS_REQ_STT_ID.Value == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__CANCEL)
                {
                    Inventec.Common.Logging.LogSystem.Error("Giao dich da that bai/bi huy: " + tdo.SO_PHIEU);
                    messageCode = KioskStatusCode.GetCode(KioskStatus.PAID);
                    messageName = "Giao dịch đã thất bại/bị hủy"; 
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

        internal bool CheckSeseTransReq(List<HIS_SESE_TRANS_REQ> hisSeseTransReq, ref string messageCode, ref string messageName)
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
                        messageCode = KioskStatusCode.GetCode(KioskStatus.PAID);
                        messageName = KioskStatusCode.GetEnumDescription(KioskStatus.PAID);
                        valid = false;
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                messageCode = KioskStatusCode.GetCode(KioskStatus.TIMEOUT_EXCEPTION);
                messageName = KioskStatusCode.GetEnumDescription(KioskStatus.TIMEOUT_EXCEPTION); 
                param.HasException = true;
                valid = false;
            }
            return valid;
        }

        internal bool CheckAmount(V_HIS_TREATMENT_FEE_1 treatmentFee, HIS_TRANS_REQ raw, List<HIS_SESE_TRANS_REQ> hisSeseTransReq, ref List<HIS_SERE_SERV> sereServ, ref HIS_DEPOSIT_REQ depositReq, ref string messageCode, ref string messageName)
        {
            bool valid = true;
            try
            {
                if (treatmentFee != null && (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE || raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE_REQ))
                {
                    if (!IsNotNullOrEmpty(hisSeseTransReq))
                    {
                        Inventec.Common.Logging.LogSystem.Error("Không có chi tiết giao dịch");
                        messageCode = KioskStatusCode.GetCode(KioskStatus.TRANS_REQ_MISSING);
                        messageName = KioskStatusCode.GetEnumDescription(KioskStatus.TRANS_REQ_MISSING);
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
                        messageCode = KioskStatusCode.GetCode(KioskStatus.TRANS_REQ_MISSING);
                        messageName = KioskStatusCode.GetEnumDescription(KioskStatus.TRANS_REQ_MISSING);
                        return false;
                    }

                    foreach (var sst in hisSeseTransReq)
                    {
                        HIS_SERE_SERV ss = sereServ.FirstOrDefault(o => o.ID == sst.SERE_SERV_ID);
                        if (!IsNotNull(ss) || Math.Abs(sst.PRICE - (ss.VIR_TOTAL_PATIENT_PRICE ?? 0)) > Constant.BANK_PRICE_DIFFERENCE)
                        {
                            Inventec.Common.Logging.LogSystem.Error(string.Format("Có sai khác giữa chi tiết giao dịch và dịch vụ. HIS_SESE_TRANS_REQ.ID:{0}, PRICE:{1}, VIR_TOTAL_PATIENT_PRICE:{2}", sst.ID, sst.PRICE, ss.VIR_TOTAL_PATIENT_PRICE));
                            messageCode = KioskStatusCode.GetCode(KioskStatus.TRANS_REQ_MISSING);
                            messageName = KioskStatusCode.GetEnumDescription(KioskStatus.TRANS_REQ_MISSING);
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
                        messageCode = KioskStatusCode.GetCode(KioskStatus.TRANS_REQ_FAIL);
                        messageName = KioskStatusCode.GetEnumDescription(KioskStatus.TRANS_REQ_FAIL);
                        return false;
                    }

                    depositReq = depositReqs.First();
                    if (!IsNotNull(depositReq) || depositReq.DEPOSIT_ID.HasValue || Math.Abs(depositReq.AMOUNT - raw.AMOUNT) >Constant.BANK_PRICE_DIFFERENCE)
                    {
                        Inventec.Common.Logging.LogSystem.Error(string.Format("Yêu cầu tạm ứng đã đóng tiền hoặc sai số tiền tạm ứng. HIS_TRANS_REQ.ID: {0}, DEPOSIT_AMOUNT: {1},REQ_AMOUNT: {2} ", raw.ID, depositReq.AMOUNT, raw.AMOUNT));
                        messageCode = KioskStatusCode.GetCode(KioskStatus.INVALID_AMOUNT);
                        messageName = KioskStatusCode.GetEnumDescription(KioskStatus.INVALID_AMOUNT);
                        valid = false;
                    }
                }
                else if (treatmentFee != null && raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TREATMENT)
                {
                    decimal? unpaid = new HisTreatmentGet().GetUnpaid(treatmentFee);
                    if (!unpaid.HasValue)
                    {
                        messageCode = KioskStatusCode.GetCode(KioskStatus.TRANS_REQ_MISSING);
                        messageName = KioskStatusCode.GetEnumDescription(KioskStatus.TRANS_REQ_MISSING);
                        Inventec.Common.Logging.LogSystem.Warn("Loi du lieu");
                        return false;
                    }

                    if (Math.Abs(unpaid.Value - raw.AMOUNT) > Constant.BANK_PRICE_DIFFERENCE)
                    {
                        messageCode = KioskStatusCode.GetCode(KioskStatus.INVALID_AMOUNT);
                        messageName = KioskStatusCode.GetEnumDescription(KioskStatus.INVALID_AMOUNT);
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
                messageCode = KioskStatusCode.GetCode(KioskStatus.TIMEOUT_EXCEPTION);
                messageName = KioskStatusCode.GetEnumDescription(KioskStatus.TIMEOUT_EXCEPTION); 
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                valid = false;
            }
            return valid;
        }

    }
}
