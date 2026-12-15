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

namespace MOS.MANAGER.Vietinbank.NotifyBill
{
    class VietinbankNotifyBillCheck : BusinessBase
    {
        public VietinbankNotifyBillCheck()
            : base()
        {

        }

        public VietinbankNotifyBillCheck(CommonParam param)
            : base(param)
        {

        }

        internal bool VerifyRequireField(VietinbankV1NotifyBillTDO tdo, ref VietinbankV1NotifyBillResultTDO error)
        {
            bool valid = true;
            try
            {
                if (tdo == null) throw new ArgumentNullException("tdo");
                if (String.IsNullOrWhiteSpace(tdo.msgId)) throw new ArgumentNullException("tdo.msgId");
                if (String.IsNullOrWhiteSpace(tdo.providerId)) throw new ArgumentNullException("tdo.providerId");
                if (String.IsNullOrWhiteSpace(tdo.transId)) throw new ArgumentNullException("tdo.transId");
                if (String.IsNullOrWhiteSpace(tdo.transTime)) throw new ArgumentNullException("tdo.transTime");
                if (String.IsNullOrWhiteSpace(tdo.amount)) throw new ArgumentNullException("tdo.amount");
                //if (String.IsNullOrWhiteSpace(tdo.bankTransId)) throw new ArgumentNullException("tdo.bankTransId");
                if (String.IsNullOrWhiteSpace(tdo.remark)) throw new ArgumentNullException("tdo.remark");
                if (String.IsNullOrWhiteSpace(tdo.currencyCode)) throw new ArgumentNullException("tdo.currencyCode");
                if (String.IsNullOrWhiteSpace(tdo.signature)) throw new ArgumentNullException("tdo.signature");
            }
            catch (ArgumentNullException ex)
            {
                LogSystem.Warn(ex);
                valid = false;
                error = new VietinbankV1NotifyBillResultTDO(BankUtil.CTG_CheckRequired__Fail, "Thieu thong tin bat buoc");
                return false;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
                error = new VietinbankV1NotifyBillResultTDO(BankUtil.CTG_CheckRequired__Fail, "Thieu thong tin bat buoc");
                return false;
            }
            return valid;
        }

        internal bool VerifyConfig(ref VietinbankV1NotifyBillResultTDO error)
        {
            bool valid = true;
            try
            {
                if (string.IsNullOrWhiteSpace(BankUtil.CTGPrivateCertPath) || string.IsNullOrWhiteSpace(BankUtil.CTGPrivateCertPass) || string.IsNullOrWhiteSpace(BankUtil.CTGPublicCertPath))
                {
                    Inventec.Common.Logging.LogSystem.Error("Thiếu thông tin cấu hình kết nối ngân hàng");
                    error = new VietinbankV1NotifyBillResultTDO(BankUtil.CTG_CheckRequired__Fail, "TThieu thong cau hinh ket noi ngan hang");
                    return false;
                }
            }
            catch (ArgumentNullException ex)
            {
                error = new VietinbankV1NotifyBillResultTDO(BankUtil.CTG_CheckRequired__Fail, "Thieu thong cau hinh ket noi ngan hang");
                Inventec.Common.Logging.LogSystem.Warn(ex);
                return false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                error = new VietinbankV1NotifyBillResultTDO(BankUtil.CTG_CheckRequired__Fail, "Thieu thong cau hinh ket noi ngan hang");
                return false;
            }
            return valid;
        }

        internal bool VerifySignature(VietinbankV1NotifyBillTDO tdo, ref VietinbankV1NotifyBillResultTDO error)
        {
            bool valid = true;
            try
            {
                string transId = !String.IsNullOrEmpty(tdo.transId) ? tdo.transId : "";
                string transTime = !String.IsNullOrEmpty(tdo.transTime) ? tdo.transTime : "";
                string custCode = !String.IsNullOrEmpty(tdo.custCode) ? tdo.custCode : "";
                string amount = !String.IsNullOrEmpty(tdo.amount) ? tdo.amount : "";
                string bankTransId = !String.IsNullOrEmpty(tdo.bankTransId) ? tdo.bankTransId : "";
                string remark = !String.IsNullOrEmpty(tdo.remark) ? tdo.remark : "";
                string signData = transId + transTime + custCode + amount + bankTransId + remark;
                if (!Crypto.Verify(tdo.signature, signData, BankUtil.CTGPublicCertPath, BankUtil.CTG_HASH_ALG))
                {
                    error = new VietinbankV1NotifyBillResultTDO(BankUtil.CTG_Signature__Fail, "Signature khong hop le");
                    Inventec.Common.Logging.LogSystem.Error("Signature khong hop le");
                    Inventec.Common.Logging.LogSystem.Error("Signature bank: " + tdo.signature);
                    Inventec.Common.Logging.LogSystem.Error("Data sign: " + signData);
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                Inventec.Common.Logging.LogSystem.Error("Co loi exception xay ra: " + ex);
                error = new VietinbankV1NotifyBillResultTDO(BankUtil.Fail, "Co loi xay ra");
                return false;
            }
            return valid;
        }

        internal bool VerifyTransReq(VietinbankV1NotifyBillTDO tdo, ref HIS_TRANS_REQ transReq, ref VietinbankV1NotifyBillResultTDO error)
        {
            bool valid = true;
            try
            {
                if (tdo.custCode.Length >= 12)
                {
                    string transReqCode = tdo.custCode.Substring(tdo.custCode.Length - 12, 12).ToString();
                    transReq = new HisTransReqGet().GetByCode(transReqCode);
                    if (!IsNotNull(transReq))
                    {
                        Inventec.Common.Logging.LogSystem.Error("Khong lay duoc thong tin giao dich: " + transReqCode);
                        error = new VietinbankV1NotifyBillResultTDO(BankUtil.CTG_TransReq__Fail, "khong lay duoc thong tin giao dich");
                        return false;
                    }
                    else if (transReq.TRANS_REQ_STT_ID.Value == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FINISHED)
                    {
                        Inventec.Common.Logging.LogSystem.Error("Giao dich da duoc cap nhat thanh cong: " + transReqCode);
                        error = new VietinbankV1NotifyBillResultTDO(BankUtil.CTG_TransReq__Fail, "Giao dich da duoc cap nhat thanh cong");
                        return false;
                    }
                    else if (transReq.TRANS_REQ_STT_ID.Value == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED && IsRetryOfUnrecordedPayment(transReq, tdo))
                    {
                        //Lan truoc chinh giao dich ngan hang nay (cung transId, chu ky hop le) da den nhung HIS loi khong ghi nhan duoc
                        //va code cu da chot "That bai". Ngan hang goi lai/tien trinh bu gui lai thi cho xu ly lai, cac buoc kiem tra
                        //nghiep vu phia sau (so tien, dich vu da thanh toan, khoa vien phi...) van chay day du.
                        Inventec.Common.Logging.LogSystem.Warn(string.Format("Yeu cau {0} dang 'That bai' nhung chua co giao dich HIS, ngan hang gui lai dung giao dich cu (transId {1}) => xu ly lai.", transReqCode, tdo.transId));
                    }
                    else if (transReq.TRANS_REQ_STT_ID.Value == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED || transReq.TRANS_REQ_STT_ID.Value == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__CANCEL)
                    {
                        Inventec.Common.Logging.LogSystem.Error("Giao dich da that bai/bi huy: " + transReqCode);
                        error = new VietinbankV1NotifyBillResultTDO(BankUtil.CTG_TransReq__Fail, "Giao dich da that bai/bi huy");
                        return false;
                    }
                    else if ((!String.IsNullOrWhiteSpace(transReq.BANK) && transReq.BANK != BankUtil.BANK_CTG_STR))
                    {
                        Inventec.Common.Logging.LogSystem.Error("Giao dich khong phai ngan hang Vietinbank: " + transReq.BANK);
                        error = new VietinbankV1NotifyBillResultTDO(BankUtil.CTG_TransReq__Fail, "Giao dich khong phai ngan hang Vietinbank");
                        return false;
                    }
                }
                else
                {
                    Inventec.Common.Logging.LogSystem.Error("Thong tin data.custCode khong dung, do dai duoi 12 ky tu: " + tdo.custCode);
                    error = new VietinbankV1NotifyBillResultTDO(BankUtil.Fail, "Thong tin data.custCode khong dung");
                    return false;
                }

            }
            catch (ArgumentNullException ex)
            {
                Inventec.Common.Logging.LogSystem.Error("Co loi exception xay ra: " + ex);
                error = new VietinbankV1NotifyBillResultTDO(BankUtil.Fail, "Co loi xay ra");
                return false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error("Co loi exception xay ra: " + ex);
                error = new VietinbankV1NotifyBillResultTDO(BankUtil.Fail, "Co loi xay ra");
                return false;
            }
            return valid;
        }

        /// <summary>
        /// Yeu cau "That bai" co duoc xu ly lai khong: chi khi lan that bai truoc chinh la giao dich ngan hang nay
        /// (BANK_TRANS_CODE = transId da luu tu callback co chu ky) va HIS chua co giao dich nao cho yeu cau.
        /// </summary>
        internal static bool IsRetryOfUnrecordedPayment(HIS_TRANS_REQ transReq, VietinbankV1NotifyBillTDO tdo)
        {
            return transReq != null
                && tdo != null
                && !String.IsNullOrWhiteSpace(transReq.BANK_TRANS_CODE)
                && transReq.BANK_TRANS_CODE == tdo.transId
                && (String.IsNullOrWhiteSpace(transReq.BANK) || transReq.BANK == BankUtil.BANK_CTG_STR)
                && !HisTransReqUtil.HasRecordedTransaction(transReq);
        }

        internal bool VerifyTreatment(HIS_TRANS_REQ transReq, ref VietinbankError error)
        {
            bool valid = true;
            try
            {
                V_HIS_TREATMENT_FEE_1 fee = new HisTreatmentGet(param).GetFeeView1ById(transReq.TREATMENT_ID.Value);
                //Kiểm tra Hồ sơ đã khóa viện phí hay chưa
                if (fee.IS_ACTIVE != Constant.IS_TRUE && fee.IS_LOCK_HEIN == Constant.IS_TRUE && transReq.TRANS_REQ_TYPE != IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TREATMENT)
                {
                    error = new VietinbankError(BankUtil.CTG_Treatment__IsLockFee_Fail, "Ho so da khoa vien phi");
                    Inventec.Common.Logging.LogSystem.Info("Ho so da khoa vien phi");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error("Co loi exception xay ra: " + ex);
                error = new VietinbankError(BankUtil.CTG_Treatment__IsLockFee_Fail, "Co loi xay ra");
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
