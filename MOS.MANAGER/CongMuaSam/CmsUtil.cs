using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace MOS.MANAGER.CongMuaSam
{
    /// <summary>
    /// Ham dung chung cho tich hop Cong mua sam: doi dinh dang, tham so SQL.
    /// </summary>
    static class CmsUtil
    {
        internal const int MAX_ROWS = 500;
        internal const int MAX_RECEIPT_DAYS = 31;
        internal const int MAX_MOVEMENT_DAYS = 366;
        internal const int MAX_ITEM_CODES = 500;

        internal const string ITEM_KIND_MEDICINE = "MEDICINE";
        internal const string ITEM_KIND_MATERIAL = "MATERIAL";

        /// <summary>yyyyMMddHHmmss -> 2026-09-10T08:30:00</summary>
        internal static string ToIso(long? time)
        {
            DateTime? d = ToDateTime(time);
            return d.HasValue ? d.Value.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture) : null;
        }

        /// <summary>yyyyMMddHHmmss -> 2026-09-10</summary>
        internal static string ToIsoDate(long? time)
        {
            DateTime? d = ToDateTime(time);
            return d.HasValue ? d.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) : null;
        }

        private static DateTime? ToDateTime(long? time)
        {
            if (!time.HasValue || time.Value <= 0) return null;
            DateTime d;
            if (DateTime.TryParseExact(time.Value.ToString(), "yyyyMMddHHmmss", CultureInfo.InvariantCulture, DateTimeStyles.None, out d))
            {
                return d;
            }
            return null;
        }

        /// <summary>
        /// Doc ngay dang yyyy-MM-dd (chap nhan ca chuoi ISO co gio, chi lay phan ngay).
        /// Tra ve so dang yyyyMMdd000000. Sai dinh dang tra false.
        /// </summary>
        internal static bool TryParseDate(string value, out long dayStart, out DateTime date)
        {
            dayStart = 0;
            date = DateTime.MinValue;
            if (String.IsNullOrWhiteSpace(value)) return false;
            string s = value.Trim();
            if (s.Length > 10) s = s.Substring(0, 10);
            if (!DateTime.TryParseExact(s, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
            {
                return false;
            }
            dayStart = long.Parse(date.ToString("yyyyMMdd", CultureInfo.InvariantCulture) + "000000");
            return true;
        }

        internal static long DayEnd(DateTime date)
        {
            return long.Parse(date.ToString("yyyyMMdd", CultureInfo.InvariantCulture) + "235959");
        }

        internal static long Now()
        {
            return long.Parse(DateTime.Now.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture));
        }

        internal static string NowIso()
        {
            return DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
        }

        /// <summary>Chuoi rong/toan khoang trang -> null (Dac ta 4.1: khong gui "").</summary>
        internal static string Clean(string value)
        {
            if (value == null) return null;
            string s = value.Trim();
            return s.Length == 0 ? null : s;
        }

        internal static string RemoveSpaces(string value)
        {
            if (value == null) return null;
            string s = new string(value.Where(c => !Char.IsWhiteSpace(c)).ToArray());
            return s.Length == 0 ? null : s;
        }

        /// <summary>Ty le 0.05 -> phan tram 5.</summary>
        internal static decimal Percent(decimal? ratio)
        {
            return (ratio ?? 0m) * 100m;
        }

        internal static bool IsTrue(long? flag)
        {
            return flag.HasValue && flag.Value == 1;
        }

        internal static int Limit(int? maxResults)
        {
            if (!maxResults.HasValue || maxResults.Value <= 0 || maxResults.Value > MAX_ROWS) return MAX_ROWS;
            return maxResults.Value;
        }

        internal static int Offset(int? offset)
        {
            return (offset.HasValue && offset.Value > 0) ? offset.Value : 0;
        }

        /// <summary>
        /// Them tham so bind va tra ve ten tham so (:paramN). Tham so bind theo vi tri.
        /// </summary>
        internal static string P(List<object> ps, object value)
        {
            ps.Add(value);
            return ":param" + ps.Count;
        }

        /// <summary>
        /// Menh de IN cho danh sach chuoi, moi phan tu la 1 tham so bind. Chia nhom 1000 (gioi han Oracle).
        /// Tra ve "(col IN (:p1,:p2) OR col IN (...))". Danh sach rong -> "1 = 0".
        /// </summary>
        internal static string InStr(List<object> ps, string col, IEnumerable<string> values)
        {
            List<string> list = values != null ? values.Where(o => o != null).Distinct().ToList() : new List<string>();
            if (list.Count == 0) return "1 = 0";
            List<string> groups = new List<string>();
            for (int i = 0; i < list.Count; i += 1000)
            {
                List<string> names = list.Skip(i).Take(1000).Select(v => P(ps, v)).ToList();
                groups.Add(col + " IN (" + String.Join(",", names) + ")");
            }
            return "(" + String.Join(" OR ", groups) + ")";
        }

        /// <summary>Menh de IN cho danh sach so (ghep truc tiep vi la so, an toan), chia nhom 1000.</summary>
        internal static string InLong(string col, IEnumerable<long> values)
        {
            List<long> list = values != null ? values.Distinct().ToList() : new List<long>();
            if (list.Count == 0) return "1 = 0";
            List<string> groups = new List<string>();
            for (int i = 0; i < list.Count; i += 1000)
            {
                groups.Add(col + " IN (" + String.Join(",", list.Skip(i).Take(1000)) + ")");
            }
            return "(" + String.Join(" OR ", groups) + ")";
        }

        /// <summary>Boc cau truy van da ORDER BY de cat trang (tuong thich Oracle 11g).</summary>
        internal static string Page(string orderedSql, List<object> ps, int offset, int limit)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("SELECT * FROM (SELECT q.*, ROWNUM AS RN__ FROM (").Append(orderedSql).Append(") q WHERE ROWNUM <= ")
              .Append(P(ps, offset + limit)).Append(") WHERE RN__ > ").Append(P(ps, offset));
            return sb.ToString();
        }
    }
}
