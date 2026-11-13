using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisRegisterReq
{
    /// <summary>
    /// Cac hang so va ham dung chung cho nghiep vu cap so thu tu tiep don co dinh danh
    /// </summary>
    static class HisRegisterReqUtil
    {
        /// <summary>
        /// Loai dinh danh nguoi benh duoc phep gui len
        /// </summary>
        internal const string IDENTITY_TYPE__CCCD = "CCCD";
        internal const string IDENTITY_TYPE__VNEID = "VNEID";
        internal const string IDENTITY_TYPE__BHYT = "BHYT";

        /// <summary>
        /// Do dai hop le cua so CCCD/CMND: 9 (CMND) hoac 12 (CCCD)
        /// </summary>
        internal static readonly int[] LENGTHS__CCCD = new int[] { 9, 12 };

        /// <summary>
        /// Do dai hop le cua ma the BHYT: 10, 15 hoac 17 ky tu
        /// </summary>
        internal static readonly int[] LENGTHS__BHYT = new int[] { 10, 15, 17 };

        /// <summary>
        /// Do dai toi da cua chuoi JSON dinh danh (theo kich thuoc cot IDENTITY_JSON)
        /// </summary>
        internal const int MAX_LENGTH__IDENTITY_JSON = 4000;

        internal static bool IsValidIdentityType(string identityType)
        {
            return IDENTITY_TYPE__CCCD.Equals(identityType, StringComparison.OrdinalIgnoreCase)
                || IDENTITY_TYPE__VNEID.Equals(identityType, StringComparison.OrdinalIgnoreCase)
                || IDENTITY_TYPE__BHYT.Equals(identityType, StringComparison.OrdinalIgnoreCase);
        }

        internal static bool IsBhytIdentity(string identityType)
        {
            return IDENTITY_TYPE__BHYT.Equals(identityType, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// So CCCD/CMND: chi chu so, dai 9 hoac 12
        /// </summary>
        internal static bool IsValidCccdNumber(string identityNumber)
        {
            return !string.IsNullOrEmpty(identityNumber)
                && LENGTHS__CCCD.Contains(identityNumber.Length)
                && identityNumber.All(char.IsDigit);
        }

        /// <summary>
        /// Ma the BHYT: dai 10, 15 hoac 17 ky tu, chi gom chu va so.
        /// Ma the BHYT thuc te co dang 2 chu cai + so (vi du DN4010112345678) nen phai chan
        /// khoang trang va ky tu la, tranh luu rac vao cot IDENTITY_NUMBER va lam lech phep dem
        /// </summary>
        internal static bool IsValidHeinCardNumber(string identityNumber)
        {
            return !string.IsNullOrEmpty(identityNumber)
                && LENGTHS__BHYT.Contains(identityNumber.Length)
                && identityNumber.All(char.IsLetterOrDigit);
        }

        /// <summary>
        /// Moc dau ngay lich hien tai dang so 14 chu so (yyyyMMdd000000).
        /// Dung dung dang gia tri ma luong cap so dang ghi vao cot REGISTER_DATE
        /// </summary>
        internal static long GetTodayRegisterDate()
        {
            return Convert.ToInt64(DateTime.Now.ToString("yyyyMMdd") + "000000");
        }

        /// <summary>
        /// Thoi diem hien tai dang so 14 chu so (yyyyMMddHHmmss)
        /// </summary>
        internal static long GetCurrentTime()
        {
            return Convert.ToInt64(DateTime.Now.ToString("yyyyMMddHHmmss"));
        }
    }
}
