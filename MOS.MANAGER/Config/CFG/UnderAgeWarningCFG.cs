using Inventec.Common.Logging;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace MOS.MANAGER.Config
{
    /// <summary>
    /// Canh bao nguoi benh duoi nguong tuoi khi dang ky kham (TK-653).
    /// Doc thang cau hinh moi lan dung, khong giu bien static, de doi khoa la co hieu luc ngay.
    /// </summary>
    class UnderAgeWarningCFG
    {
        private const string THRESHOLD_CFG = "HIS.Desktop.Plugins.Register.WarningUnderAge.Threshold";
        private const string CALC_MODE_CFG = "HIS.Desktop.Plugins.Register.WarningUnderAge.CalcMode";
        private const string IGNORE_EMERGENCY_CFG = "HIS.Desktop.Plugins.Register.WarningUnderAge.IgnoreEmergency";
        private const string EXCLUDE_ROOM_CODES_CFG = "HIS.Desktop.Plugins.Register.WarningUnderAge.ExcludeRoomCodes";
        private const string APPLY_REGISTER_V1_CFG = "HIS.Desktop.Plugins.Register.WarningUnderAge.ApplyRegisterV1";
        private const string REGISTER_V2_MODE_CFG = "HIS.Desktop.Plugins.RegisterV2.WarningUnderAge.Mode";
        private const string SERVER_CHECK_CFG = "HIS.Desktop.Plugins.RegisterV2.WarningUnderAge.ServerCheck";
        private const string KIOSK_MODE_CFG = "HIS.Desktop.Plugins.RegisterExamKiosk.WarningUnderAge.Mode";

        private const string MODE__BLOCK = "2";
        private const int DEFAULT_THRESHOLD = 16;

        internal enum ServerCheckOption
        {
            /// <summary>May chu khong kiem</summary>
            NONE = 0,
            /// <summary>Kiem yeu cau tu Tiep don 2, va Tiep don khi ap dung cho Tiep don ban cu</summary>
            RECEPTION = 1,
            /// <summary>Nhu RECEPTION, them moi yeu cau khong co co nguon</summary>
            ALL = 2
        }

        /// <summary>
        /// Nguong tuoi, tu 0 tro xuong la tat. Khong phai so thi dung 16
        /// </summary>
        internal static int THRESHOLD
        {
            get
            {
                int result;
                return int.TryParse(GetValue(THRESHOLD_CFG), out result) ? result : DEFAULT_THRESHOLD;
            }
        }

        internal static bool IS_BLOCK_KIOSK
        {
            get { return GetValue(KIOSK_MODE_CFG) == MODE__BLOCK; }
        }

        internal static bool IS_BLOCK_RECEPTION
        {
            get { return GetValue(REGISTER_V2_MODE_CFG) == MODE__BLOCK; }
        }

        internal static ServerCheckOption SERVER_CHECK
        {
            get
            {
                string value = GetValue(SERVER_CHECK_CFG);
                if (value == "1") return ServerCheckOption.RECEPTION;
                if (value == "2") return ServerCheckOption.ALL;
                return ServerCheckOption.NONE;
            }
        }

        internal static bool IS_APPLY_REGISTER_V1
        {
            get { return GetValue(APPLY_REGISTER_V1_CFG) == "1"; }
        }

        internal static bool IS_IGNORE_EMERGENCY
        {
            get { return GetValue(IGNORE_EMERGENCY_CFG) != "0"; }
        }

        /// <summary>
        /// Tat ca phong da chon deu nam trong danh sach ma phong duoc mien thi moi mien
        /// </summary>
        internal static bool IsExcludedRooms(List<long> roomIds)
        {
            if (roomIds == null || roomIds.Count == 0) return false;

            List<string> codes = GetValue(EXCLUDE_ROOM_CODES_CFG).Split(',').Select(o => o.Trim().ToUpper()).Where(o => o.Length > 0).ToList();
            if (codes.Count == 0 || HisExecuteRoomCFG.DATA == null) return false;

            HashSet<long> excludeRoomIds = new HashSet<long>(HisExecuteRoomCFG.DATA
                .Where(o => o.EXECUTE_ROOM_CODE != null && codes.Contains(o.EXECUTE_ROOM_CODE.Trim().ToUpper()))
                .Select(o => o.ROOM_ID));
            return roomIds.All(o => excludeRoomIds.Contains(o));
        }

        /// <summary>
        /// Nguoi benh co duoi nguong tuoi tai thoi diem time hay khong, chi so phan ngay.
        /// Khong can co chi co nam sinh: ngay sinh 01/01 thi tinh theo ngay sinh nhat hay tru nam deu cho cung ket qua.
        /// </summary>
        /// <param name="dob">yyyyMMddHHmmss</param>
        /// <param name="time">yyyyMMddHHmmss</param>
        internal static bool IsUnderAge(long dob, long time, int threshold)
        {
            DateTime? dobDate = ToDate(dob);
            DateTime? checkDate = ToDate(time);
            if (threshold <= 0 || !dobDate.HasValue || !checkDate.HasValue || dobDate.Value > checkDate.Value) return false;

            if (GetValue(CALC_MODE_CFG) == "2")
            {
                return checkDate.Value.Year - dobDate.Value.Year < threshold;
            }
            return checkDate.Value < dobDate.Value.AddYears(threshold);
        }

        private static DateTime? ToDate(long time)
        {
            DateTime result;
            string value = time.ToString();
            if (value.Length >= 8 && DateTime.TryParseExact(value.Substring(0, 8), "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out result))
            {
                return result;
            }
            return null;
        }

        private static string GetValue(string code)
        {
            return (ConfigUtil.GetStrConfig(code) ?? "").Trim();
        }
    }
}
