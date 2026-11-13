using Inventec.Common.Logging;
using System;

namespace MOS.MANAGER.HisTreatment.Hoc3176
{
    /// <summary>Trang thai day ban tin len Trung tam dieu hanh y te (cot HOC_CHECKIN_RESULT)</summary>
    public enum Hoc3176ResultOption
    {
        /// <summary>Day len cong thanh cong (cong tra code=200, message=success)</summary>
        SUCCESS = 1,

        /// <summary>Day len cong that bai — tien trinh nen se quet day lai</summary>
        FAIL = 2
    }

    /// <summary>Ket qua mot lan day ban tin</summary>
    public class Hoc3176SyncResultADO
    {
        public bool Success { get; set; }
        public string Message { get; set; }

        /// <summary>Ma giao dich cong tra ve — moc duy nhat de doi soat voi doi tac sau nay</summary>
        public string TransactionCode { get; set; }

        public static Hoc3176SyncResultADO Fail(string message)
        {
            return new Hoc3176SyncResultADO() { Success = false, Message = message };
        }

        public static Hoc3176SyncResultADO Ok(string message, string transactionCode)
        {
            return new Hoc3176SyncResultADO() { Success = true, Message = message, TransactionCode = transactionCode };
        }
    }

    /// <summary>
    /// Thong tin ket noi Trung tam dieu hanh y te — doc tu khoa
    /// MOS.HIS_KSK_SYNC.HSSK_HOC_2062_CONNECTION_INFO (DUNG CHUNG voi lien thong Kham suc khoe
    /// va voi Frontend, khong tao khoa moi de mat khau chi nam o mot cho).
    ///
    /// Dinh dang: MaCsyt|Username|Password|ClientId|MaTinh|GrantType|TokenUrl|PushUrl|PrivateKey
    /// 5 truong dau BAT BUOC. PushUrl (parts[7]) la duong gui cua KSK -> KHONG dung cho KCB.
    /// PrivateKey (parts[8]) cong hien khong yeu cau ky request.
    /// </summary>
    public class Hoc3176ConnectionADO
    {
        private const string DEFAULT_TOKEN_URL = "https://ptsso.vncare.vn/auth/realms/hsskv3/protocol/openid-connect/token";
        private const string DEFAULT_GRANT_TYPE = "password";

        public string MaCsyt { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string ClientId { get; set; }
        public string MaTinh { get; set; }
        public string GrantType { get; set; }
        public string TokenUrl { get; set; }

        /// <summary>
        /// Gia tri THUC SU gui o header 'csyt': cong doi MA CO SO KCB 5 KY TU (trung MA_CSKCB trong
        /// ban tin), KHONG phai ma don vi 13 so cua lien thong Kham suc khoe. Khoa dung chung dang
        /// giu ma 13 so -> uu tien MaCsyt neu du 5 ky tu, nguoc lai lay Username (tai khoan cong cap
        /// chinh la ma CSKCB). Giu nguyen logic nay giong Frontend de 2 ben gui cung mot gia tri.
        /// </summary>
        public string MaCsytHeader
        {
            get
            {
                if (IsMaCskcb(this.MaCsyt)) return this.MaCsyt;
                if (IsMaCskcb(this.Username)) return this.Username;
                return this.MaCsyt;
            }
        }

        private static bool IsMaCskcb(string value)
        {
            return !string.IsNullOrWhiteSpace(value) && value.Trim().Length == 5;
        }

        /// <summary>Tra ve null khi khoa cau hinh thieu truong bat buoc -> caller bo qua dong bo</summary>
        public static Hoc3176ConnectionADO Parse(string configValue)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(configValue)) return null;

                string[] parts = configValue.Split('|');
                Hoc3176ConnectionADO result = new Hoc3176ConnectionADO();
                result.MaCsyt = GetPart(parts, 0);
                result.Username = GetPart(parts, 1);
                result.Password = GetPart(parts, 2);
                result.ClientId = GetPart(parts, 3);
                result.MaTinh = GetPart(parts, 4);

                string grantType = GetPart(parts, 5);
                result.GrantType = !string.IsNullOrWhiteSpace(grantType) ? grantType : DEFAULT_GRANT_TYPE;

                string tokenUrl = GetPart(parts, 6);
                result.TokenUrl = !string.IsNullOrWhiteSpace(tokenUrl) ? tokenUrl : DEFAULT_TOKEN_URL;

                if (string.IsNullOrEmpty(result.MaCsyt)
                    || string.IsNullOrEmpty(result.Username)
                    || string.IsNullOrEmpty(result.Password)
                    || string.IsNullOrEmpty(result.ClientId)
                    || string.IsNullOrEmpty(result.MaTinh))
                {
                    LogSystem.Warn("HOC 3176: khoa MOS.HIS_KSK_SYNC.HSSK_HOC_2062_CONNECTION_INFO thieu truong bat buoc. Can dinh dang: MaCsyt|Username|Password|ClientId|MaTinh|GrantType|TokenUrl|PushUrl|PrivateKey");
                    return null;
                }

                return result;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        private static string GetPart(string[] arr, int index)
        {
            return (arr != null && index < arr.Length && arr[index] != null) ? arr[index].Trim() : null;
        }
    }
}
