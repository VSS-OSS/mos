using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.Vietinbank.NotifyBill;
using MOS.SDO;
using MOS.TDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace MOS.MANAGER.HisTransReq.BankRecover
{
    /// <summary>
    /// Ra soat va bu giao dich QR VietinBank (BANK = CTG): ngan hang da bao thanh toan (callback notify-bill co chu ky)
    /// nhung HIS chua ghi nhan giao dich (loi DB/cau hinh/he thong luc nhan callback).
    /// Cach bu: gui lai chinh callback goc da luu (HIS_TRANS_REQ.BANK_JSON_DATA) vao luong xu ly thong bao thanh toan
    /// (VietinbankNotifyBill) => chu ky ngan hang duoc kiem lai, moi buoc kiem tra nghiep vu (so tien, dich vu da thanh toan,
    /// khoa vien phi...) chay day du, so thu/phong thu ngan/thu ngan dung nhu luong thuong. Khong insert tay giao dich.
    /// - Tu dong (job BankRecover): chi xu ly yeu cau dang "Yeu cau" da luu callback, tao trong AUTO_SCAN_DAYS ngay gan nhat.
    /// - Thu cong (api HisTransReq/BankRecover): them ca yeu cau "That bai"; yeu cau "Huy" chi liet ke de xu ly tay.
    /// </summary>
    public class HisTransReqBankRecover : BusinessBase
    {
        internal const int AUTO_SCAN_DAYS = 3;
        private static int isAutoRunning = 0;

        public HisTransReqBankRecover()
            : base()
        {
        }

        public HisTransReqBankRecover(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(HisTransReqBankRecoverSDO data, ref List<HisTransReqBankRecoverResultSDO> resultData)
        {
            bool result = false;
            try
            {
                long from = data.CreateTimeFrom ?? Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now.AddDays(-AUTO_SCAN_DAYS)).Value;
                long to = data.CreateTimeTo ?? Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now).Value;
                List<long> ids = data.TransReqIds != null ? data.TransReqIds.Where(o => o > 0).Distinct().ToList() : null;

                List<HIS_TRANS_REQ> candidates = this.GetCandidates(ids, from, to, false);
                resultData = new List<HisTransReqBankRecoverResultSDO>();
                foreach (HIS_TRANS_REQ transReq in candidates)
                {
                    resultData.Add(this.Recover(transReq, data.IsCheckOnly));
                }

                if (ids != null && ids.Count > 0)
                {
                    foreach (long id in ids.Where(o => !candidates.Exists(c => c.ID == o)))
                    {
                        HIS_TRANS_REQ transReq = new HisTransReqGet().GetById(id);
                        HisTransReqBankRecoverResultSDO r = transReq != null ? this.MakeResult(transReq) : new HisTransReqBankRecoverResultSDO() { TRANS_REQ_ID = id };
                        r.RECOVER_MESSAGE = transReq == null
                            ? "Khong tim thay yeu cau thanh toan"
                            : "Khong thuoc dien can bu: da co giao dich tren HIS, chua nhan thong bao thanh toan cua ngan hang, hoac khong phai QR VietinBank";
                        resultData.Add(r);
                    }
                }

                LogSystem.Info(string.Format("BankRecover (thu cong, IsCheckOnly={0}): {1} yeu cau can bu, da bu {2}.", data.IsCheckOnly, candidates.Count, resultData.Count(o => o.IS_RECOVERED)));
                result = true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        /// <summary>
        /// Goi tu job. Chi chay tren MOS master (cum co nhieu MOS thi khong de 2 may cung bu 1 yeu cau).
        /// </summary>
        public void RunAuto()
        {
            if (Interlocked.CompareExchange(ref isAutoRunning, 1, 0) != 0)
            {
                LogSystem.Info("Tien trinh bu giao dich QR dang chay, bo qua lan nay.");
                return;
            }
            try
            {
                if (SystemCFG.IS_SLAVE)
                {
                    return;
                }
                long from = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now.AddDays(-AUTO_SCAN_DAYS)).Value;
                long to = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now).Value;
                List<HIS_TRANS_REQ> candidates = this.GetCandidates(null, from, to, true);
                if (candidates == null || candidates.Count == 0)
                {
                    return;
                }

                LogSystem.Warn(string.Format("Tien trinh bu giao dich QR: {0} yeu cau ngan hang da bao thanh toan nhung HIS chua ghi nhan.", candidates.Count));
                int recovered = 0;
                foreach (HIS_TRANS_REQ transReq in candidates)
                {
                    HisTransReqBankRecoverResultSDO r = this.Recover(transReq, false);
                    if (r.IS_RECOVERED)
                    {
                        recovered++;
                    }
                    LogSystem.Warn(string.Format("Bu giao dich QR {0} (transId {1}, so tien {2}, ho so {3}): {4}", r.TRANS_REQ_CODE, r.BANK_TRANS_CODE, r.AMOUNT, r.TDL_TREATMENT_CODE, r.RECOVER_MESSAGE));
                }
                LogSystem.Warn(string.Format("Tien trinh bu giao dich QR: da ghi nhan {0}/{1} yeu cau.", recovered, candidates.Count));
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            finally
            {
                Interlocked.Exchange(ref isAutoRunning, 0);
            }
        }

        /// <summary>
        /// Yeu cau QR VietinBank da nhan thong bao thanh toan (co BANK_TRANS_CODE) ma HIS chua ghi nhan giao dich.
        /// isAuto: chi lay yeu cau "Yeu cau" da luu callback (dang cho bu); nguoc lai lay ca "That bai" va "Huy".
        /// </summary>
        private List<HIS_TRANS_REQ> GetCandidates(List<long> ids, long from, long to, bool isAuto)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("SELECT R.* FROM HIS_TRANS_REQ R WHERE R.BANK = :param1 AND R.BANK_TRANS_CODE IS NOT NULL");
            if (isAuto)
            {
                sb.Append(" AND R.TRANS_REQ_STT_ID = ").Append(IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__REQUEST);
                sb.Append(" AND R.BANK_JSON_DATA IS NOT NULL");
            }
            else
            {
                sb.Append(" AND R.TRANS_REQ_STT_ID IN (")
                    .Append(IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__REQUEST).Append(", ")
                    .Append(IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED).Append(", ")
                    .Append(IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__CANCEL).Append(")");
            }
            sb.Append(" AND NOT EXISTS (SELECT 1 FROM HIS_TRANSACTION T WHERE T.TRANS_REQ_ID = R.ID");
            sb.Append(" AND (NVL(R.TRANS_REQ_TYPE, 0) <> ").Append(IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TRANSACTION);
            sb.Append(" OR T.BANK_TRANSACTION_CODE IS NOT NULL))");

            List<HIS_TRANS_REQ> result = null;
            if (ids != null && ids.Count > 0)
            {
                sb.Append(" AND %IN_CLAUSE% ORDER BY R.ID");
                Dictionary<string, object> ps = new Dictionary<string, object>();
                SqlBind.AddP(ps, MOS.MANAGER.HisTransReq.QrPayment.BankUtil.BANK_CTG_STR); //:param1 dung truoc %IN_CLAUSE% => AddP truoc AddIn
                string sql = sb.ToString().Replace("%IN_CLAUSE%", SqlBind.AddIn(ps, "R.ID", ids));
                result = DAOWorker.SqlDAO.GetSql<HIS_TRANS_REQ>(sql, ps);
            }
            else
            {
                sb.Append(" AND R.CREATE_TIME BETWEEN :param2 AND :param3 ORDER BY R.ID");
                result = DAOWorker.SqlDAO.GetSql<HIS_TRANS_REQ>(sb.ToString(), MOS.MANAGER.HisTransReq.QrPayment.BankUtil.BANK_CTG_STR, from, to);
            }
            return result ?? new List<HIS_TRANS_REQ>();
        }

        private HisTransReqBankRecoverResultSDO Recover(HIS_TRANS_REQ transReq, bool isCheckOnly)
        {
            HisTransReqBankRecoverResultSDO r = this.MakeResult(transReq);
            try
            {
                VietinbankV1NotifyBillTDO payload = this.GetStoredPayload(transReq);
                r.HAS_BANK_DATA = payload != null;

                if (transReq.TRANS_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__CANCEL)
                {
                    r.RECOVER_MESSAGE = "Yeu cau da bi huy nhung ngan hang bao da thanh toan: doi chieu sao ke va xu ly thu cong (hoan tien hoac thu tay).";
                    return r;
                }
                if (payload == null)
                {
                    r.RECOVER_MESSAGE = "Chua luu thong bao thanh toan co chu ky cua ngan hang (phat sinh truoc ban sua): gui lai callback goc lay tu log vao api/vietinbank/v1/notify-bill, hoac doi chieu sao ke va xu ly thu cong.";
                    return r;
                }
                if (isCheckOnly)
                {
                    r.RECOVER_MESSAGE = "Bu duoc (da luu thong bao thanh toan cua ngan hang).";
                    return r;
                }

                LogSystem.Info(string.Format("Bu giao dich QR: gui lai thong bao thanh toan da luu. TRANS_REQ_CODE: {0}, transId: {1}, trang thai: {2}", transReq.TRANS_REQ_CODE, payload.transId, transReq.TRANS_REQ_STT_ID));
                VietinbankV1NotifyBillResultTDO replay = new VietinbankNotifyBill(new CommonParam()).Run(payload);

                HIS_TRANS_REQ after = new HisTransReqGet().GetById(transReq.ID);
                if (after != null)
                {
                    r.TRANS_REQ_STT_ID = after.TRANS_REQ_STT_ID;
                    r.BANK_MESSAGE = after.BANK_MESSAGE;
                }
                r.IS_RECOVERED = after != null && after.TRANS_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FINISHED;
                if (r.IS_RECOVERED)
                {
                    r.TRANSACTION_CODE = DAOWorker.SqlDAO.GetSqlSingle<string>("SELECT MAX(TRANSACTION_CODE) FROM HIS_TRANSACTION WHERE TRANS_REQ_ID = :param1", transReq.ID);
                    r.RECOVER_MESSAGE = "Da ghi nhan giao dich.";
                }
                else
                {
                    string reason;
                    if (replay != null && replay.errorCode == MOS.MANAGER.Vietinbank.BankUtil.CTG_Signature__Fail)
                    {
                        reason = "chu ky ngan hang tren thong bao thanh toan da luu khong hop le (du lieu BANK_JSON_DATA bi sua hoac doi chung thu ngan hang)";
                    }
                    else if (replay != null && replay.errorCode == MOS.MANAGER.Vietinbank.BankUtil.CTG_TransReq__Fail)
                    {
                        reason = "trang thai yeu cau khong cho phep xu ly lai (da hoan thanh, da huy, hoac 'That bai' voi giao dich ngan hang khac)";
                    }
                    else if (after != null && !String.IsNullOrWhiteSpace(after.BANK_MESSAGE))
                    {
                        reason = after.BANK_MESSAGE;
                    }
                    else
                    {
                        reason = replay != null ? "ma " + replay.errorCode : "khong co ket qua";
                    }
                    r.RECOVER_MESSAGE = "Chua ghi nhan duoc: " + reason;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                r.RECOVER_MESSAGE = "Co loi xay ra: " + ex.Message;
            }
            return r;
        }

        /// <summary>
        /// Callback goc da luu. Chi dung khi khop dung giao dich ngan hang (transId) va dung yeu cau (custCode ket thuc bang ma yeu cau).
        /// </summary>
        private VietinbankV1NotifyBillTDO GetStoredPayload(HIS_TRANS_REQ transReq)
        {
            if (String.IsNullOrWhiteSpace(transReq.BANK_JSON_DATA))
            {
                return null;
            }
            try
            {
                VietinbankV1NotifyBillTDO payload = Newtonsoft.Json.JsonConvert.DeserializeObject<VietinbankV1NotifyBillTDO>(transReq.BANK_JSON_DATA);
                if (payload == null
                    || String.IsNullOrWhiteSpace(payload.signature)
                    || payload.transId != transReq.BANK_TRANS_CODE
                    || String.IsNullOrWhiteSpace(payload.custCode)
                    || String.IsNullOrWhiteSpace(transReq.TRANS_REQ_CODE)
                    || !payload.custCode.EndsWith(transReq.TRANS_REQ_CODE))
                {
                    LogSystem.Warn("BANK_JSON_DATA khong phai thong bao thanh toan VietinBank cua yeu cau nay. TRANS_REQ_CODE: " + transReq.TRANS_REQ_CODE);
                    return null;
                }
                return payload;
            }
            catch (Exception ex)
            {
                LogSystem.Warn("Khong doc duoc BANK_JSON_DATA. TRANS_REQ_CODE: " + transReq.TRANS_REQ_CODE + ". " + ex.Message);
                return null;
            }
        }

        private HisTransReqBankRecoverResultSDO MakeResult(HIS_TRANS_REQ transReq)
        {
            HisTransReqBankRecoverResultSDO r = new HisTransReqBankRecoverResultSDO();
            r.TRANS_REQ_ID = transReq.ID;
            r.TRANS_REQ_CODE = transReq.TRANS_REQ_CODE;
            r.TRANS_REQ_TYPE = transReq.TRANS_REQ_TYPE;
            r.AMOUNT = transReq.AMOUNT;
            r.BANK = transReq.BANK;
            r.BANK_TRANS_CODE = transReq.BANK_TRANS_CODE;
            r.CREATE_TIME = transReq.CREATE_TIME;
            r.TDL_TREATMENT_CODE = transReq.TDL_TREATMENT_CODE;
            r.TDL_PATIENT_CODE = transReq.TDL_PATIENT_CODE;
            r.TDL_PATIENT_NAME = transReq.TDL_PATIENT_NAME;
            r.REQUEST_LOGINNAME = transReq.REQUEST_LOGINNAME;
            r.TRANS_REQ_STT_ID_BEFORE = transReq.TRANS_REQ_STT_ID;
            r.TRANS_REQ_STT_ID = transReq.TRANS_REQ_STT_ID;
            r.BANK_MESSAGE = transReq.BANK_MESSAGE;
            r.HAS_BANK_DATA = !String.IsNullOrWhiteSpace(transReq.BANK_JSON_DATA);
            return r;
        }
    }
}
