using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;

namespace MOS.MANAGER.Config
{
    /// <summary>
    /// Cau hinh tich hop truc dat lich kham iHanoi - DLK Gateway (vCong 62017).
    /// Doc tu Web.config (khong luu HIS_CONFIG vi bang nay doc duoc qua API).
    /// Chua cau hinh tai khoan hoac khoa ky token: tu choi cap token.
    /// </summary>
    public class HisIHanoiCFG
    {
        private const string USERNAME_APP = "MOS.IHANOI.Username";
        private const string PASSWORD_SHA256_APP = "MOS.IHANOI.PasswordSha256";
        private const string TOKEN_SECRET_APP = "MOS.IHANOI.TokenSecret";
        private const string TOKEN_EXPIRE_SECONDS_APP = "MOS.IHANOI.TokenExpireSeconds";
        private const string HOSPITAL_NAME_APP = "MOS.IHANOI.HospitalName";
        private const string ALLOWED_IPS_APP = "MOS.IHANOI.AllowedIps";
        private const string MAX_BOOKING_DAYS_APP = "MOS.IHANOI.MaxBookingDays";

        internal const long TOKEN_EXPIRE_SECONDS_DEFAULT = 3600;
        internal const int MAX_BOOKING_DAYS_DEFAULT = 30;

        /// <summary>Tai khoan HIS cap cho Gateway goi token/take.</summary>
        public static string USERNAME
        {
            get { return Trim(ConfigurationManager.AppSettings[USERNAME_APP]); }
        }

        /// <summary>Chuoi bam SHA256 (hex) cua mat khau - Gateway gui len dung dang nay.</summary>
        public static string PASSWORD_SHA256
        {
            get { return Trim(ConfigurationManager.AppSettings[PASSWORD_SHA256_APP]); }
        }

        /// <summary>Khoa bi mat ky token (HMAC SHA256).</summary>
        public static string TOKEN_SECRET
        {
            get { return Trim(ConfigurationManager.AppSettings[TOKEN_SECRET_APP]); }
        }

        public static long TOKEN_EXPIRE_SECONDS
        {
            get
            {
                long v;
                return long.TryParse(ConfigurationManager.AppSettings[TOKEN_EXPIRE_SECONDS_APP], out v) && v > 0 ? v : TOKEN_EXPIRE_SECONDS_DEFAULT;
            }
        }

        /// <summary>Ten benh vien tra ve trong ping de Gateway doi soat.</summary>
        public static string HOSPITAL_NAME
        {
            get { return Trim(ConfigurationManager.AppSettings[HOSPITAL_NAME_APP]); }
        }

        /// <summary>So ngay duoc dat truoc tinh tu hom nay: pham vi tra ngay nghi (va gioi han ngay dat lich).</summary>
        public static int MAX_BOOKING_DAYS
        {
            get
            {
                int v;
                return int.TryParse(ConfigurationManager.AppSettings[MAX_BOOKING_DAYS_APP], out v) && v > 0 ? v : MAX_BOOKING_DAYS_DEFAULT;
            }
        }

        /// <summary>Danh sach IP duoc goi. Rong = khong kiem IP.</summary>
        public static List<string> ALLOWED_IPS
        {
            get
            {
                string value = ConfigurationManager.AppSettings[ALLOWED_IPS_APP];
                if (String.IsNullOrWhiteSpace(value)) return new List<string>();
                return value.Split(new char[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(o => o.Trim()).Where(o => o.Length > 0).Distinct().ToList();
            }
        }

        private static string Trim(string value)
        {
            return value != null ? value.Trim() : null;
        }
    }
}
