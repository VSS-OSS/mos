using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.KioskRegister
{
    /// <summary>
    /// Cac ham dung chung cho luong cap so thu tu tiep don qua cay Ki-ot.
    /// Giu nguyen dieu kien kha dung cua day nhu luong IssueOrderNumber hien co.
    /// </summary>
    static class KioskRegisterUtil
    {
        /// <summary>
        /// Loai dinh danh nguoi benh cay Ki-ot duoc phep gui len
        /// </summary>
        internal const string IDENTITY_TYPE__CCCD = "CCCD";
        internal const string IDENTITY_TYPE__MDDYT = "MDDYT";
        internal const string IDENTITY_TYPE__BHYT = "BHYT";

        /// <summary>
        /// Dinh dang so dinh danh theo tung loai
        /// </summary>
        internal const string PATTERN__CCCD = @"^\d{12}$";
        //Ma dinh danh y te: 10 chu so (ma so BHXH) hoac 12 chu so (so CCCD).
        //Chi nhan dung 2 do dai nay, khong nhan 11 chu so vi khong hop le voi ca hai nghiep vu.
        internal const string PATTERN__MDDYT = @"^(\d{10}|\d{12})$";
        //So the BHYT: 15 ky tu (dinh dang cu) hoac 17 ky tu (dinh dang moi).
        //Dung lai hang so dung chung o BhytConstant de sau nay noi them do dai khong phai sua 2 noi.
        internal static readonly int[] LENGTHS__BHYT = new int[]
        {
            BhytConstant.HEIN_NUMBER_LENGTH,
            BhytConstant.HEIN_NUMBER_LENGTH_NEW
        };

        /// <summary>
        /// Kiem tra do dai so the BHYT co thuoc cac do dai duoc chap nhan hay khong
        /// </summary>
        internal static bool IsValidHeinCardLength(string heinCardNumber)
        {
            return !string.IsNullOrEmpty(heinCardNumber)
                && LENGTHS__BHYT.Contains(heinCardNumber.Length);
        }


        /// <summary>
        /// Lay cac day dang hoat dong, chua bi xoa, con trong khung gio cap so
        /// va chua cham gioi han hang cho.
        /// Dieu kien lay giong luong HisRegisterGateIssueOrderNumber de 2 duong cap so khong lech nhau.
        /// </summary>
        internal static List<HIS_REGISTER_GATE> GetAvailableGates(long? departmentId)
        {
            string sqlQuery = "SELECT GATE.* FROM HIS_REGISTER_GATE GATE"
                + " WHERE GATE.IS_ACTIVE = 1 AND NVL(GATE.IS_DELETE, 0) = 0"
                + " AND (GATE.WAITING_LIMIT IS NULL OR (GATE.WAITING_LIMIT IS NOT NULL AND (NVL(GATE.CURRENT_ISSUED_NUMBER, 0) - NVL(GATE.CURRENT_CALLED_NUMBER, 0) < GATE.WAITING_LIMIT)))";

            List<HIS_REGISTER_GATE> gates = null;
            if (departmentId.HasValue)
            {
                //Tham so cua GetSql duoc gan theo vi tri, moi :paramN la 1 doi so
                gates = DAOWorker.SqlDAO.GetSql<HIS_REGISTER_GATE>(sqlQuery + " AND GATE.DEPARTMENT_ID = :param1", departmentId.Value);
            }
            else
            {
                gates = DAOWorker.SqlDAO.GetSql<HIS_REGISTER_GATE>(sqlQuery);
            }

            if (gates == null)
            {
                return null;
            }

            DateTime now = DateTime.Now;
            return gates.Where(o => IsInTime(now, o.HOUR_FROM, o.HOUR_TO, o.MINUTE_FROM, o.MINUTE_TO)).ToList();
        }

        /// <summary>
        /// Kiem tra thoi diem hien tai con trong khung gio cap so cua day.
        /// Giu nguyen cach so sanh cua HisRegisterGateIssueOrderNumber.
        /// </summary>
        internal static bool IsInTime(DateTime dt, long? from_hour, long? to_hour, long? from_minute, long? to_minute)
        {
            try
            {
                if (from_hour.HasValue && dt.Hour < from_hour.Value)
                {
                    return false;
                }

                if (to_hour.HasValue && dt.Hour > to_hour.Value)
                {
                    return false;
                }

                if (from_minute.HasValue && dt.Minute < from_minute.Value)
                {
                    return false;
                }

                if (to_minute.HasValue && dt.Minute > to_minute.Value)
                {
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        /// <summary>
        /// Moc bat dau chu ky hien tai cua day.
        /// Mac dinh la dau ngay hien tai; day bat "Dat lai sau 12h" va hien tai tu 12h tro di
        /// thi moc la 12h cung ngay.
        /// </summary>
        internal static long GetCycleFromTime(HIS_REGISTER_GATE gate, DateTime now)
        {
            if (gate != null
                && gate.IS_RESET_AFTER_NOON == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE
                && now.Hour >= 12)
            {
                return Convert.ToInt64(now.ToString("yyyyMMdd") + "120000");
            }
            return Convert.ToInt64(now.ToString("yyyyMMdd") + "000000");
        }

        /// <summary>
        /// Dem so dang cho / so dang goi / so da cap gan nhat cua tung day trong chu ky hien tai.
        /// </summary>
        internal static Dictionary<long, DaySoCounter> GetCounters(List<long> gateIds, DateTime now)
        {
            Dictionary<long, DaySoCounter> result = new Dictionary<long, DaySoCounter>();
            try
            {
                if (gateIds == null || gateIds.Count == 0)
                {
                    return result;
                }

                long registerDate = Convert.ToInt64(now.ToString("yyyyMMdd") + "000000");

                string sql = "SELECT REQ.REGISTER_GATE_ID AS GATE_ID,"
                    + " NVL(MAX(REQ.NUM_ORDER), 0) AS CURRENT_ISSUED_NUMBER,"
                    + " NVL(MAX(CASE WHEN REQ.CALL_TIME IS NOT NULL THEN REQ.NUM_ORDER END), 0) AS CURRENT_CALLED_NUMBER,"
                    + " COUNT(CASE WHEN REQ.CALL_TIME IS NULL AND NVL(REQ.IS_SKIPPED, 0) = 0 THEN 1 END) AS WAITING_COUNT"
                    + " FROM HIS_REGISTER_REQ REQ"
                    + " WHERE REQ.REGISTER_DATE = :param1 AND NVL(REQ.IS_DELETE, 0) = 0"
                    + " GROUP BY REQ.REGISTER_GATE_ID";

                List<DaySoCounter> counters = DAOWorker.SqlDAO.GetSql<DaySoCounter>(sql, registerDate);
                if (counters != null)
                {
                    foreach (DaySoCounter counter in counters.Where(o => gateIds.Contains(o.GATE_ID)))
                    {
                        if (!result.ContainsKey(counter.GATE_ID))
                        {
                            result.Add(counter.GATE_ID, counter);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
            return result;
        }
    }

    class DaySoCounter
    {
        public long GATE_ID { get; set; }
        public long CURRENT_ISSUED_NUMBER { get; set; }
        public long CURRENT_CALLED_NUMBER { get; set; }
        public long WAITING_COUNT { get; set; }

        internal long CurrentIssuedNumber { get { return this.CURRENT_ISSUED_NUMBER; } }
        internal long CurrentCalledNumber { get { return this.CURRENT_CALLED_NUMBER; } }
        internal long WaitingCount { get { return this.WAITING_COUNT; } }
    }
}
