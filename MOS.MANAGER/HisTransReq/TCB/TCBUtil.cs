using Inventec.Common.Logging;
using Inventec.Core;
using MOS.MANAGER.HisTransReq.QrPayment;
using MOS.TDO;
using Org.BouncyCastle.Crypto.Parameters;
using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace MOS.MANAGER.HisTransReq.TCB
{
    /// <summary>
    /// Ha tang dung chung cho ket noi Techcombank QR247:
    /// - Cache khoa PEM (doc file 1 lan, dung lai)
    /// - Cache access token (han 24h, tru hao 5 phut)
    /// - Cac ham tien ich dung chung cho cac Proccesor TCB
    /// </summary>
    internal static class TCBUtil
    {
        /// <summary>So phut tru hao truoc khi token het han thi da lay token moi.</summary>
        private const int TOKEN_EXPIRY_BUFFER_MINUTE = 5;

        /// <summary>Thoi gian hieu luc QR mac dinh (phut) khi cau hinh de trong.</summary>
        internal const string DEFAULT_ORDER_DURATION = "30";

        internal const string DEFAULT_ORDER_NARRATIVE = "TT Benh vien";

        #region Cache khoa PEM

        private static readonly object keyLock = new object();
        private static RsaKeyParameters omPublicKey;
        private static RsaPrivateCrtKeyParameters hisPrivateKey;

        /// <summary>Public key cua OneMount. Dung de ma hoa request va verify chu ky response/callback.</summary>
        internal static RsaKeyParameters OmPublicKey
        {
            get
            {
                if (omPublicKey == null)
                {
                    lock (keyLock)
                    {
                        if (omPublicKey == null)
                        {
                            omPublicKey = TCBCrypto.ReadPublicKey(BankUtil.TCBPublicKeyPath);
                        }
                    }
                }
                return omPublicKey;
            }
        }

        /// <summary>Private key cua HIS. Dung de ky request va giai ma response/callback.</summary>
        internal static RsaPrivateCrtKeyParameters HisPrivateKey
        {
            get
            {
                if (hisPrivateKey == null)
                {
                    lock (keyLock)
                    {
                        if (hisPrivateKey == null)
                        {
                            hisPrivateKey = TCBCrypto.ReadPrivateKey(BankUtil.TCBPrivateKeyPath);
                        }
                    }
                }
                return hisPrivateKey;
            }
        }

        /// <summary>Xoa cache khoa (dung khi doi khoa ma khong muon restart App Pool).</summary>
        internal static void InvalidateKeys()
        {
            lock (keyLock)
            {
                omPublicKey = null;
                hisPrivateKey = null;
            }
        }

        #endregion

        #region Cache access token

        private static readonly object tokenLock = new object();
        private static TCBTokenDataTDO tokenCache;

        /// <summary>
        /// Lay access token. Tra ve token trong cache neu con han, nguoc lai goi lai TCB.
        /// Tra ve null neu lay token that bai.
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
                if (tokenCache != null
                    && !string.IsNullOrWhiteSpace(tokenCache.access_token)
                    && tokenCache.expires_at.HasValue
                    && tokenCache.expires_at.Value > DateTime.Now.AddMinutes(TOKEN_EXPIRY_BUFFER_MINUTE))
                {
                    return tokenCache.access_token;
                }

                TCBTokenDataTDO fresh = null;
                TCBApiClient tokenClient = new TCBApiClient(param);
                if (!tokenClient.GetToken(ref fresh) || fresh == null || string.IsNullOrWhiteSpace(fresh.access_token))
                {
                    error = tokenClient.LastError ?? new MOS.MANAGER.Base.IntegrationError.IntegrationException(
                        MOS.MANAGER.Base.IntegrationError.ErrorSource.Partner, TCBApiClient.PARTNER, "Phản hồi lấy token của Techcombank không có access_token");
                    LogSystem.Error("TCB: lay access token that bai. " + error.Message);
                    return null;
                }

                fresh.expires_at = DateTime.Now.AddSeconds(fresh.expires_in > 0 ? fresh.expires_in : 3600);
                tokenCache = fresh;
                LogSystem.Info("TCB: da lay access token moi, het han luc " + fresh.expires_at.Value.ToString("yyyy-MM-dd HH:mm:ss"));
                return tokenCache.access_token;
            }
        }

        /// <summary>Xoa token khoi cache. Goi khi TCB tra ve ma loi token het han/khong hop le.</summary>
        internal static void InvalidateToken()
        {
            lock (tokenLock)
            {
                tokenCache = null;
            }
        }

        #endregion

        #region Dung meta response tra ve cho TCB

        internal static TCBCallbackResponseTDO MakeOk(string requestId)
        {
            return MakeMeta(BankUtil.TCB_CODE_SUCCESS, "OK", requestId);
        }

        internal static TCBCallbackResponseTDO MakeMeta(int code, string message, string requestId)
        {
            return new TCBCallbackResponseTDO
            {
                meta = new TCBMetaTDO
                {
                    code = code,
                    message = message,
                    request_id = requestId
                }
            };
        }

        #endregion

        #region Tien ich

        /// <summary>Kiem tra da cau hinh du thong tin ket noi TCB chua.</summary>
        internal static bool IsConnectionConfigured()
        {
            return !string.IsNullOrWhiteSpace(BankUtil.TCBBaseURI)
                && !string.IsNullOrWhiteSpace(BankUtil.TCBClientId)
                && !string.IsNullOrWhiteSpace(BankUtil.TCBClientSecret)
                && !string.IsNullOrWhiteSpace(BankUtil.TCBPrivateKeyPath)
                && !string.IsNullOrWhiteSpace(BankUtil.TCBPublicKeyPath)
                && File.Exists(BankUtil.TCBPrivateKeyPath)
                && File.Exists(BankUtil.TCBPublicKeyPath);
        }

        /// <summary>Timeout goi API TCB (giay). Mac dinh 30 neu cau hinh sai/thieu.</summary>
        internal static int TimeoutSecond
        {
            get
            {
                int v;
                if (!string.IsNullOrWhiteSpace(BankUtil.TCBTimeoutSecond)
                    && int.TryParse(BankUtil.TCBTimeoutSecond, out v) && v > 0 && v <= 600)
                {
                    return v;
                }
                return 30;
            }
        }

        internal static string Truncate(string src, int max)
        {
            if (string.IsNullOrEmpty(src)) return src;
            return src.Length > max ? src.Substring(0, max) : src;
        }

        /// <summary>
        /// Chuan hoa order_narrative theo yeu cau NAPAS/TCB: chi giu [a-zA-Z0-9] va khoang trang,
        /// bo dau tieng Viet, cat toi da max ky tu.
        /// </summary>
        internal static string NormalizeNarrative(string src, int max)
        {
            if (string.IsNullOrWhiteSpace(src)) return Truncate(DEFAULT_ORDER_NARRATIVE, max);

            string decomposed = src.Normalize(NormalizationForm.FormD);
            StringBuilder sb = new StringBuilder(decomposed.Length);
            foreach (char c in decomposed)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;
                if (c == 'đ') { sb.Append('d'); continue; }
                if (c == 'Đ') { sb.Append('D'); continue; }
                if (c < 128 && char.IsLetterOrDigit(c)) { sb.Append(c); continue; }
                if (char.IsWhiteSpace(c)) { sb.Append(' '); }
            }

            string result = Regex.Replace(sb.ToString(), @"\s+", " ").Trim();
            if (string.IsNullOrWhiteSpace(result)) result = DEFAULT_ORDER_NARRATIVE;
            return Truncate(result, max);
        }

        /// <summary>Escape dau nhay don truoc khi ghep vao cau SQL. Bat buoc dung o job AutoQueryOrder.</summary>
        internal static string EscapeSql(string src)
        {
            if (string.IsNullOrEmpty(src)) return "";
            return src.Replace("'", "''");
        }

        /// <summary>Parse so tien tu chuoi TCB tra ve. Tra ve 0 neu khong parse duoc.</summary>
        internal static decimal ParseAmount(string src)
        {
            if (string.IsNullOrWhiteSpace(src)) return 0m;
            decimal v;
            if (decimal.TryParse(src, NumberStyles.Any, CultureInfo.InvariantCulture, out v)) return v;
            if (decimal.TryParse(src, out v)) return v;
            return 0m;
        }

        /// <summary>Doc so phut hieu luc QR tu cau hinh, fallback ve mac dinh neu khong hop le.</summary>
        internal static string ResolveOrderDuration(string configured)
        {
            int v;
            if (!string.IsNullOrWhiteSpace(configured) && int.TryParse(configured.Trim(), out v) && v >= 1)
            {
                return v.ToString(CultureInfo.InvariantCulture);
            }
            return DEFAULT_ORDER_DURATION;
        }

        #endregion
    }
}
