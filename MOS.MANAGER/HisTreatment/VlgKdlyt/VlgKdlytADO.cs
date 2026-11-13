using Inventec.Common.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTreatment.VlgKdlyt
{
    /// <summary>
    /// Trang thai day su kien len Cong tiep nhan KDLYT Vinh Long, ghi vao cot VLG_*_RESULT cua HIS_TREATMENT
    /// </summary>
    public enum VlgKdlytResultOption
    {
        /// <summary>Cong da tiep nhan (ACCEPTED / ACCEPTED_DUPLICATE, status QUEUED)</summary>
        SUCCESS = 1,

        /// <summary>Gui that bai hoac thieu du lieu bat buoc</summary>
        FAIL = 2,
    }

    /// <summary>
    /// Loai su kien lien thong thuoc pham vi Phase 3 (BE). Cac su kien con lai do FE dam nhiem.
    /// </summary>
    public enum VlgKdlytEventType
    {
        CHECK_IN = 1,
        EXAM = 2,
    }

    /// <summary>Ket qua day 1 su kien len cong</summary>
    public class VlgKdlytSyncResultADO
    {
        public bool Success { get; set; }
        public string Message { get; set; }

        public static VlgKdlytSyncResultADO Fail(string message)
        {
            return new VlgKdlytSyncResultADO() { Success = false, Message = message };
        }

        public static VlgKdlytSyncResultADO Ok(string message)
        {
            return new VlgKdlytSyncResultADO() { Success = true, Message = message };
        }
    }

    /// <summary>
    /// Thong tin ket noi Cong tiep nhan KDLYT Vinh Long, parse tu khoa cau hinh dung chung voi FE:
    /// <c>MOS.HIS_KSK_SYNC.VLG_2062_CONNECTION_INFO</c> — dinh dang
    /// <c>MaDonVi|Username|Password|TokenUrl|PushUrl</c>.
    /// Toi thieu 3 truong dau; 2 URL de trong = cong CHINH THUC.
    /// PushUrl la duong dan cua nhom KSK 2062 (FE dung), BE KHONG dung — BE tu dung duong dan
    /// nhom Kham chua benh tu dia chi goc suy ra tu TokenUrl.
    /// </summary>
    public class VlgKdlytConnectionADO
    {
        /// <summary>Tai lieu "API Document CongTiepNhan" V1.3 muc 1 — dia chi API chinh thuc</summary>
        private const string DEFAULT_BASE_URL = "https://congtiepnhan.kdlyt.vinhlong.vn";

        private const string API_TOKEN = "/api/xac-thuc/token";
        private const string API_CHECK_IN = "/api/kham-chua-benh/check-in";
        private const string API_EXAM = "/api/kham-chua-benh/bat-dau-kham";
        private const string API_MARK = "/api/";
        private const int MIN_FIELD_COUNT = 3;

        /// <summary>Ma don vi do tinh cap — dung lam MA_CSKCB, PHAI khop ma_don_vi cua token (lech -> 403 ORG_MISMATCH)</summary>
        public string MaDonVi { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }

        /// <summary>Dia chi goc (khong co duoi /api/...), suy ra tu TokenUrl cua khoa cau hinh</summary>
        public string BaseUrl { get; set; }

        public string TokenUrl { get; set; }
        public string CheckInUrl { get; set; }
        public string ExamUrl { get; set; }

        public static VlgKdlytConnectionADO Parse(string configValue)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(configValue))
                {
                    return null;
                }

                string[] parts = configValue.Split('|');
                if (parts.Length < MIN_FIELD_COUNT)
                {
                    LogSystem.Warn("VLG KDLYT: cau hinh MOS.HIS_KSK_SYNC.VLG_2062_CONNECTION_INFO khong hop le, can it nhat 3 phan tu MaDonVi|Username|Password");
                    return null;
                }

                string maDonVi = GetPart(parts, 0);
                string username = GetPart(parts, 1);
                string password = GetPart(parts, 2);
                if (string.IsNullOrWhiteSpace(maDonVi)
                    || string.IsNullOrWhiteSpace(username)
                    || string.IsNullOrWhiteSpace(password))
                {
                    LogSystem.Warn("VLG KDLYT: cau hinh thieu ma don vi / tai khoan / mat khau");
                    return null;
                }

                VlgKdlytConnectionADO result = new VlgKdlytConnectionADO();
                result.MaDonVi = maDonVi;
                result.Username = username;
                result.Password = password;

                string tokenUrl = GetPart(parts, 3);
                result.BaseUrl = GetBaseUrl(tokenUrl);
                result.TokenUrl = !string.IsNullOrWhiteSpace(tokenUrl) ? tokenUrl : (result.BaseUrl + API_TOKEN);
                result.CheckInUrl = result.BaseUrl + API_CHECK_IN;
                result.ExamUrl = result.BaseUrl + API_EXAM;
                return result;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        public string GetApi(VlgKdlytEventType eventType)
        {
            return eventType == VlgKdlytEventType.CHECK_IN ? this.CheckInUrl : this.ExamUrl;
        }

        /// <summary>
        /// Dia chi goc = phan dung truoc "/api/" cua TokenUrl. Khai bao TokenUrl cong thu nghiem
        /// (https://dev-congtiepnhan.kdlyt.vinhlong.vn/api/xac-thuc/token) thi BE cung ban vao cong thu nghiem.
        /// Bo trong TokenUrl -> cong chinh thuc.
        /// </summary>
        private static string GetBaseUrl(string tokenUrl)
        {
            if (string.IsNullOrWhiteSpace(tokenUrl))
            {
                return DEFAULT_BASE_URL;
            }

            string value = tokenUrl.Trim();
            int index = value.IndexOf(API_MARK, StringComparison.OrdinalIgnoreCase);
            if (index > 0)
            {
                return value.Substring(0, index);
            }

            while (value.EndsWith("/"))
            {
                value = value.Substring(0, value.Length - 1);
            }
            return !string.IsNullOrWhiteSpace(value) ? value : DEFAULT_BASE_URL;
        }

        private static string GetPart(string[] parts, int index)
        {
            return (parts != null && index < parts.Length && parts[index] != null) ? parts[index].Trim() : null;
        }
    }
}
