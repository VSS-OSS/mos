using Inventec.Common.Logging;
using Inventec.Core;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisTransReq.QrPayment;
using MOS.TDO;
using System;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace MOS.MANAGER.HisTransReq.VCB
{
    /// <summary>
    /// Tien ich dung chung cho tich hop Vietcombank Acquirer Hub (ACQHUB) - tai lieu VCBPARTNER v1.1.0.
    /// </summary>
    internal static class VCBUtil
    {
        private static readonly object tokenLock = new object();

        /// <summary>Lay token moi truoc khi het han bao nhieu phut</summary>
        private const int TOKEN_EXPIRY_BUFFER_MINUTE = 5;

        private const int DEFAULT_TIMEOUT_SECOND = 30;

        #region Cau hinh

        /// <summary>
        /// Cau hinh VCBInfo co PartnerCode thi di theo chuan ACQHUB.
        /// Khong co PartnerCode thi giu nguyen luong VCB cu (context/payload/signature).
        /// </summary>
        internal static bool IsAcqHub(HisTransReqCFG.VCBConfigInfo cfg)
        {
            return cfg != null && !string.IsNullOrWhiteSpace(cfg.PartnerCode);
        }

        /// <summary>Cau hinh ket noi chieu HIS -> VCB (Web.config)</summary>
        internal static bool IsConnectionConfigured()
        {
            return !string.IsNullOrWhiteSpace(BankUtil.VCBBaseURI)
                && !string.IsNullOrWhiteSpace(BankUtil.VCBUrlToken)
                && !string.IsNullOrWhiteSpace(BankUtil.VCBClientId)
                && !string.IsNullOrWhiteSpace(BankUtil.VCBClientSecret)
                && !string.IsNullOrWhiteSpace(BankUtil.VCBAcqChecksumKey)
                && !string.IsNullOrWhiteSpace(BankUtil.VCBAcqUrlInitialize);
        }

        /// <summary>Cau hinh merchant toi thieu de goi ACQHUB</summary>
        internal static bool IsMerchantConfigured(HisTransReqCFG.VCBConfigInfo cfg)
        {
            return IsAcqHub(cfg)
                && !string.IsNullOrWhiteSpace(cfg.MID)
                && !string.IsNullOrWhiteSpace(cfg.TID);
        }

        internal static int TimeoutSecond
        {
            get
            {
                int value;
                if (!string.IsNullOrWhiteSpace(BankUtil.VCBAcqTimeoutSecond)
                    && int.TryParse(BankUtil.VCBAcqTimeoutSecond.Trim(), out value) && value > 0)
                {
                    return value;
                }
                return DEFAULT_TIMEOUT_SECOND;
            }
        }

        /// <summary>Thay {0} trong duong dan API bang partnerCode (neu co)</summary>
        internal static string BuildUrl(string template, string partnerCode)
        {
            if (string.IsNullOrWhiteSpace(template)) return template;
            return template.Contains("{0}") ? string.Format(template, partnerCode) : template;
        }

        #endregion

        #region Token (muc 3.2)

        /// <summary>
        /// Lay access token, dung chung cache VCBCFG voi luong VCB cu (cung API /oauth/token).
        /// </summary>
        internal static string GetAccessToken(CommonParam param)
        {
            Exception error = null;
            return GetAccessToken(param, ref error);
        }

        /// <summary>
        /// Nhu GetAccessToken(param), them ly do that bai da gan nguon loi (vCong 62522) de bao cho nguoi dung.
        /// </summary>
        internal static string GetAccessToken(CommonParam param, ref Exception error)
        {
            lock (tokenLock)
            {
                VCBTokenTDO cache = VCBCFG.DATA;
                if (cache != null
                    && !string.IsNullOrWhiteSpace(cache.access_token)
                    && cache.expires_at.HasValue
                    && cache.expires_at.Value > DateTime.Now.AddMinutes(TOKEN_EXPIRY_BUFFER_MINUTE))
                {
                    return cache.access_token;
                }

                VCBTokenTDO fresh = null;
                VCBApiClient tokenClient = new VCBApiClient(param);
                if (!tokenClient.GetToken(ref fresh) || fresh == null || string.IsNullOrWhiteSpace(fresh.access_token))
                {
                    error = tokenClient.LastError ?? new MOS.MANAGER.Base.IntegrationError.IntegrationException(
                        MOS.MANAGER.Base.IntegrationError.ErrorSource.Partner, VCBApiClient.PARTNER, "Phản hồi lấy token của Vietcombank không có access_token");
                    LogSystem.Error("VCB ACQHUB: lay access token that bai. " + error.Message);
                    return null;
                }

                double expiresIn;
                if (string.IsNullOrWhiteSpace(fresh.expires_in) || !double.TryParse(fresh.expires_in, NumberStyles.Any, CultureInfo.InvariantCulture, out expiresIn) || expiresIn <= 0)
                {
                    expiresIn = 3600;
                }
                fresh.expires_at = DateTime.Now.AddSeconds(expiresIn);
                VCBCFG.setData(fresh);
                LogSystem.Info("VCB ACQHUB: da lay access token moi, het han luc " + fresh.expires_at.Value.ToString("yyyy-MM-dd HH:mm:ss"));
                return fresh.access_token;
            }
        }

        /// <summary>Xoa token khoi cache. Goi khi VCB tra ve HTTP 401.</summary>
        internal static void InvalidateToken()
        {
            lock (tokenLock)
            {
                VCBCFG.setData(null);
            }
        }

        #endregion

        #region Checksum

        /// <summary>
        /// checksum = UPPER(MD5(UPPER(p1|p2|...|pn|checksumKey))).
        /// Truong khong co gia tri thi de trong (Empty).
        /// </summary>
        internal static string MakeChecksum(string checksumKey, params string[] parts)
        {
            string data = string.Join("|", parts.Select(o => o ?? "").Concat(new string[] { checksumKey ?? "" }));
            using (MD5 md5 = MD5.Create())
            {
                byte[] hash = md5.ComputeHash(Encoding.UTF8.GetBytes(data.ToUpper()));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in hash)
                {
                    sb.Append(b.ToString("X2"));
                }
                return sb.ToString();
            }
        }

        internal static bool IsChecksumMatch(string expected, string actual)
        {
            return !string.IsNullOrWhiteSpace(actual)
                && string.Equals(expected, actual.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>So tien VND khong co phan thap phan, tuong duong String.Format("{0:0}", amount)</summary>
        internal static string FormatAmount(decimal amount)
        {
            return Math.Round(amount, 0, MidpointRounding.AwayFromZero).ToString("0", CultureInfo.InvariantCulture);
        }

        internal static decimal RoundAmount(decimal amount)
        {
            return Math.Round(amount, 0, MidpointRounding.AwayFromZero);
        }

        #endregion

        #region Du lieu dung chung

        /// <summary>Muc 2.3.1 Audit Data</summary>
        internal static VCBAcqAuditDataTDO MakeAuditData(HisTransReqCFG.VCBConfigInfo cfg)
        {
            VCBAcqAuditDataTDO audit = new VCBAcqAuditDataTDO();
            audit.channel = !string.IsNullOrWhiteSpace(cfg.Channel) ? cfg.Channel : cfg.PartnerCode;
            audit.channelIp = Truncate(!string.IsNullOrWhiteSpace(cfg.ChannelIp) ? cfg.ChannelIp : GetLocalIp(), 20);
            audit.channelUser = Truncate(!string.IsNullOrWhiteSpace(cfg.ChannelUser) ? cfg.ChannelUser : cfg.PartnerCode, 50);
            audit.channelUserBranch = Truncate(cfg.ChannelUserBranch ?? "", 20);
            audit.channelTime = DateTime.Now.ToString("yyyyMMddHHmmss");
            return audit;
        }

        internal static bool IsPayStatusSuccess(string payStatus)
        {
            return !string.IsNullOrWhiteSpace(payStatus)
                && BankUtil.VCB_ACQ_PAY_STATUS_SUCCESS.Contains(payStatus.Trim());
        }

        internal static QrPaymentVietcombankResultTDO MakeAdviceResult(string code, string message, string txnId)
        {
            QrPaymentVietcombankResultTDO result = new QrPaymentVietcombankResultTDO();
            result.code = code;
            result.message = message;
            if (code == BankUtil.VCB_ACQ_CODE_SUCCESS && !string.IsNullOrWhiteSpace(txnId))
            {
                result.data = new QrPaymentVietcombankResultDataTDO() { txnId = txnId };
            }
            return result;
        }

        /// <summary>
        /// Thoi gian hach toan tu bao co (postingDate dd-MM-yyyy + pcTime HHmmss), khong co thi lay txnDate.
        /// Tra ve dang so yyyyMMddHHmmss de ghi HIS_TRANSACTION.BANK_TRANSACTION_TIME. Khong xac dinh duoc thi lay gio hien tai.
        /// </summary>
        internal static string ResolveBankTime(string postingDate, string pcTime, string txnDate)
        {
            DateTime date;
            string[] dateFormats = new string[] { "dd-MM-yyyy", "dd/MM/yyyy", "yyyyMMdd", "yyyy-MM-dd" };
            string dateStr = !string.IsNullOrWhiteSpace(postingDate) ? postingDate.Trim() : (txnDate ?? "").Trim();
            if (!string.IsNullOrWhiteSpace(dateStr) && DateTime.TryParseExact(dateStr, dateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
            {
                string time = Regex.Replace(pcTime ?? "", "[^0-9]", "");
                if (time.Length == 5) time = "0" + time;
                if (time.Length != 6) time = "000000";
                return date.ToString("yyyyMMdd") + time;
            }
            return Inventec.Common.DateTime.Get.Now().ToString();
        }

        /// <summary>QR payload chi nhan chu khong dau, toi da 19 ky tu (muc 3.3 billInfo)</summary>
        internal static string NormalizeBillInfo(string src)
        {
            if (string.IsNullOrWhiteSpace(src)) return "";
            string normalized = src.Normalize(NormalizationForm.FormD);
            string result = Regex.Replace(normalized, @"\p{IsCombiningDiacriticalMarks}+", "");
            result = result.Replace("đ", "d").Replace("Đ", "D");
            result = Regex.Replace(result, @"[^a-zA-Z0-9 ]", " ");
            result = Regex.Replace(result, @"\s+", " ").Trim();
            return Truncate(result, BankUtil.VCB_ACQ_BILL_INFO_MAX_LENGTH).Trim();
        }

        internal static string Truncate(string src, int max)
        {
            if (string.IsNullOrEmpty(src) || src.Length <= max) return src;
            return src.Substring(0, max);
        }

        internal static string EscapeSql(string src)
        {
            return string.IsNullOrEmpty(src) ? src : src.Replace("'", "''");
        }

        private static string GetLocalIp()
        {
            try
            {
                IPAddress ip = Dns.GetHostAddresses(Dns.GetHostName())
                    .FirstOrDefault(o => o.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(o));
                return ip != null ? ip.ToString() : "127.0.0.1";
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
                return "127.0.0.1";
            }
        }

        #endregion
    }
}
