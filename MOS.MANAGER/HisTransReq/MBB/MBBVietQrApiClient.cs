using Inventec.Common.Logging;
using Inventec.Core;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.HisTransReq.QrPayment;
using MOS.TDO;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;

namespace MOS.MANAGER.HisTransReq.MBB
{
    /// <summary>
    /// Bao goi HTTP toi bo API VietQR (MB-MMS) cua MBBank.
    /// Hien chi dung cho API huy ma QR (DeleteQR - dac ta muc 1.16), xac thuc OAuth2 (muc 1.3).
    ///
    /// Cau hinh:
    ///   - BaseURI: dung chung MOS.MANAGER.MBbank.BaseURI (Web.config)
    ///   - UrlToken/UrlDeleteQr: MOS.MANAGER.MBbank.UrlToken / UrlDeleteQr (Web.config), trong thi dung mac dinh theo dac ta
    ///   - Thong tin xac thuc (Web.config, do MB-MMS cap):
    ///       MOS.MANAGER.MBbank.TokenUser / TokenPass : Basic auth khi lay token
    ///       MOS.MANAGER.MBbank.ApiUsername / ApiSecretKey : header username / secretKey khi goi API
    /// </summary>
    internal class MBBVietQrApiClient : BusinessBase
    {
        private const int DEFAULT_TIMEOUT_SECOND = 20;
        private const int DEFAULT_TOKEN_EXPIRES_SECOND = 300;
        private const int TOKEN_EXPIRY_BUFFER_SECOND = 60;

        private static readonly JsonSerializerSettings JSON_SETTINGS = new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore
        };

        private static readonly object tokenLock = new object();
        private static string cachedToken;
        private static DateTime tokenExpireAt = DateTime.MinValue;

        /// <summary>errorCode cua lan goi DeleteQR gan nhat. Null neu khong nhan duoc response hop le.</summary>
        internal string LastErrorCode { get; private set; }

        /// <summary>errorDesc cua lan goi DeleteQR gan nhat.</summary>
        internal string LastErrorDesc { get; private set; }

        /// <summary>HTTP status cua lan goi gan nhat. 0 neu loi ket noi/timeout.</summary>
        internal int LastHttpStatus { get; private set; }

        /// <summary>True neu loi do khong lay duoc token.</summary>
        internal bool IsTokenFailed { get; private set; }

        /// <summary>
        /// vCong 62522: ly do that bai (da gan nguon loi) cua lan goi DeleteQr/lay token gan nhat khi khong nhan duoc response hop le; null neu nhan duoc.
        /// Client khong tu dua thong bao vao param - caller dung IntegrationErrorUtil.SetException(param, en, MBBVietQrApiClient.PARTNER, LastError)
        /// (IsTokenFailed = true thi nen dung SetLoginError voi LastError.Message).
        /// </summary>
        internal Exception LastError { get; private set; }

        internal static readonly IntegrationPartner PARTNER = IntegrationPartner.Bank("MB Bank");

        internal MBBVietQrApiClient(CommonParam param)
            : base(param)
        {
        }

        #region Cau hinh

        private static string UrlToken
        {
            get
            {
                return !string.IsNullOrWhiteSpace(BankUtil.MBBUrlToken) ? BankUtil.MBBUrlToken : BankUtil.MBB_URL_TOKEN_DEFAULT;
            }
        }

        private static string UrlDeleteQr
        {
            get
            {
                return !string.IsNullOrWhiteSpace(BankUtil.MBBUrlDeleteQr) ? BankUtil.MBBUrlDeleteQr : BankUtil.MBB_URL_DELETE_QR_DEFAULT;
            }
        }

        /// <summary>
        /// Du thong tin ket noi: MOS.MANAGER.MBbank.BaseURI, TokenUser, TokenPass, ApiUsername, ApiSecretKey.
        /// </summary>
        internal static bool IsConnectionConfigured()
        {
            return !string.IsNullOrWhiteSpace(BankUtil.MBBBaseURI)
                && !string.IsNullOrWhiteSpace(BankUtil.MBBTokenUser)
                && !string.IsNullOrWhiteSpace(BankUtil.MBBTokenPass)
                && !string.IsNullOrWhiteSpace(BankUtil.MBBApiUsername)
                && !string.IsNullOrWhiteSpace(BankUtil.MBBApiSecretKey);
        }

        #endregion

        #region Token

        /// <summary>
        /// Lay access token. Con han thi lay tu cache, nguoc lai goi API token cua MB.
        /// Tra ve null neu that bai.
        /// </summary>
        internal string GetAccessToken(bool forceRefresh)
        {
            lock (tokenLock)
            {
                if (!forceRefresh && !string.IsNullOrWhiteSpace(cachedToken) && tokenExpireAt > DateTime.Now)
                {
                    return cachedToken;
                }

                MBBVietQrTokenResultTDO tokenResult = null;
                if (!this.RequestToken(ref tokenResult))
                {
                    cachedToken = null;
                    return null;
                }

                int expiresIn;
                if (!int.TryParse(tokenResult.expires_in, out expiresIn) || expiresIn <= 0)
                {
                    expiresIn = DEFAULT_TOKEN_EXPIRES_SECOND;
                }
                cachedToken = tokenResult.access_token;
                tokenExpireAt = DateTime.Now.AddSeconds(Math.Max(expiresIn - TOKEN_EXPIRY_BUFFER_SECOND, 1));
                LogSystem.Info("MBB VietQR: da lay access token moi, het han luc " + tokenExpireAt.ToString("yyyy-MM-dd HH:mm:ss"));
                return cachedToken;
            }
        }

        internal static void InvalidateToken()
        {
            lock (tokenLock)
            {
                cachedToken = null;
                tokenExpireAt = DateTime.MinValue;
            }
        }

        private bool RequestToken(ref MBBVietQrTokenResultTDO result)
        {
            string responseData = "";
            this.LastError = null;
            try
            {
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(BankUtil.MBBBaseURI);
                    client.Timeout = TimeSpan.FromSeconds(DEFAULT_TIMEOUT_SECOND);
                    string basic = Convert.ToBase64String(Encoding.UTF8.GetBytes(string.Format("{0}:{1}", BankUtil.MBBTokenUser, BankUtil.MBBTokenPass)));
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", basic);
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    FormUrlEncodedContent content = new FormUrlEncodedContent(new List<KeyValuePair<string, string>>
                    {
                        new KeyValuePair<string, string>("grant_type", BankUtil.MBB_VIETQR_GRANT_TYPE)
                    });

                    HttpResponseMessage resp = client.PostAsync(UrlToken, content).Result;
                    this.LastHttpStatus = (int)resp.StatusCode;
                    responseData = resp.Content.ReadAsStringAsync().Result;
                    if (!resp.IsSuccessStatusCode)
                    {
                        //Khong log response day du vi co the chua thong tin nhay cam
                        LogSystem.Error(string.Format("MBB VietQR: lay token that bai. Url: {0}. StatusCode: {1}", UrlToken, this.LastHttpStatus));
                        //vCong 62522: khong dua body vao thong bao (giu nguyen nguyen tac khong lo thong tin nhay cam)
                        this.LastError = IntegrationHttpError.FromStatus(PARTNER, FullUrl(UrlToken), this.LastHttpStatus, resp.ReasonPhrase, null);
                        return false;
                    }

                    try
                    {
                        result = JsonConvert.DeserializeObject<MBBVietQrTokenResultTDO>(responseData);
                    }
                    catch (Exception exParse)
                    {
                        this.LastError = new IntegrationException(ErrorSource.Partner, PARTNER, "Phản hồi lấy token của MB Bank không đúng định dạng (" + exParse.Message + ")", exParse);
                        throw;
                    }
                    if (result == null || string.IsNullOrWhiteSpace(result.access_token))
                    {
                        LogSystem.Error("MBB VietQR: lay token that bai, response khong co access_token. StatusCode: " + this.LastHttpStatus);
                        this.LastError = new IntegrationException(ErrorSource.Partner, PARTNER, "Phản hồi lấy token của MB Bank không có access_token (" + FullUrl(UrlToken) + ")");
                        return false;
                    }
                    return true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error("MBB VietQR: lay token that bai. Url: " + UrlToken);
                LogSystem.Error(ex);
                if (this.LastError == null)
                {
                    this.LastError = IntegrationHttpError.WrapCall(ex, PARTNER, FullUrl(UrlToken));
                }
                return false;
            }
        }

        /// <summary>BaseURI + duong dan API de hien thi trong thong bao loi.</summary>
        private static string FullUrl(string path)
        {
            if (string.IsNullOrWhiteSpace(BankUtil.MBBBaseURI) || string.IsNullOrWhiteSpace(path) || path.StartsWith("http", StringComparison.OrdinalIgnoreCase)) return path;
            return BankUtil.MBBBaseURI.TrimEnd('/') + "/" + path.TrimStart('/');
        }

        #endregion

        #region DeleteQR

        /// <summary>
        /// Goi API huy ma QR (DeleteQR). Tra ve true neu nhan duoc response JSON hop le
        /// (khong phan biet thanh cong hay that bai nghiep vu - caller xet LastErrorCode / result).
        /// Gap HTTP 401 thi lay lai token va thu lai DUNG 1 lan.
        /// </summary>
        internal bool DeleteQr(MBBDeleteQrRequestTDO body, string transReqCode, ref MBBDeleteQrResultTDO result)
        {
            this.LastErrorCode = null;
            this.LastErrorDesc = null;
            this.LastHttpStatus = 0;
            this.IsTokenFailed = false;
            this.LastError = null;

            string token = this.GetAccessToken(false);
            if (string.IsNullOrWhiteSpace(token))
            {
                this.IsTokenFailed = true;
                if (this.LastError == null) this.LastError = IntegrationHttpError.NoResponse(PARTNER, "lấy token");
                return false;
            }

            bool unauthorized = false;
            bool ok = this.CallDeleteQr(body, transReqCode, token, ref result, ref unauthorized);
            if (!ok && unauthorized)
            {
                LogSystem.Warn("MBB VietQR: token khong hop le (401), lay lai token va goi lai DeleteQR. TRANS_REQ_CODE=" + transReqCode);
                InvalidateToken();
                token = this.GetAccessToken(true);
                if (string.IsNullOrWhiteSpace(token))
                {
                    this.IsTokenFailed = true;
                    if (this.LastError == null) this.LastError = IntegrationHttpError.NoResponse(PARTNER, "lấy token");
                    return false;
                }
                ok = this.CallDeleteQr(body, transReqCode, token, ref result, ref unauthorized);
            }
            return ok;
        }

        private bool CallDeleteQr(MBBDeleteQrRequestTDO body, string transReqCode, string token, ref MBBDeleteQrResultTDO result, ref bool unauthorized)
        {
            unauthorized = false;
            this.LastError = null;
            string clientMessageId = Guid.NewGuid().ToString();
            string responseData = "";
            string fullUrl = FullUrl(UrlDeleteQr);
            try
            {
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(BankUtil.MBBBaseURI);
                    client.Timeout = TimeSpan.FromSeconds(DEFAULT_TIMEOUT_SECOND);

                    //HttpClient.DeleteAsync khong cho gui body nen dung HttpRequestMessage
                    HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Delete, UrlDeleteQr);
                    req.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    req.Headers.Add("clientMessageId", clientMessageId);
                    req.Headers.Add("username", BankUtil.MBBApiUsername);
                    req.Headers.Add("secretKey", BankUtil.MBBApiSecretKey);
                    req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    req.Content = new StringContent(JsonConvert.SerializeObject(body, JSON_SETTINGS), Encoding.UTF8, "application/json");

                    LogSystem.Info(string.Format("MBB VietQR DeleteQR request. clientMessageId={0}, TRANS_REQ_CODE={1}, qrCode=...{2}, referenceLabelCode={3}",
                        clientMessageId, transReqCode, MaskQr(body.qrCode), body.referenceLabelCode));

                    HttpResponseMessage resp = client.SendAsync(req).Result;
                    this.LastHttpStatus = (int)resp.StatusCode;
                    responseData = resp.Content != null ? resp.Content.ReadAsStringAsync().Result : "";

                    LogSystem.Info(string.Format("MBB VietQR DeleteQR response. clientMessageId={0}, TRANS_REQ_CODE={1}, StatusCode={2}, responseData={3}",
                        clientMessageId, transReqCode, this.LastHttpStatus, responseData));

                    if (resp.StatusCode == HttpStatusCode.Unauthorized)
                    {
                        unauthorized = true;
                        this.LastError = IntegrationHttpError.FromStatus(PARTNER, fullUrl, this.LastHttpStatus, resp.ReasonPhrase, responseData);
                        return false;
                    }

                    if (string.IsNullOrWhiteSpace(responseData))
                    {
                        this.LastError = resp.IsSuccessStatusCode
                            ? IntegrationHttpError.NoResponse(PARTNER, "hủy mã QR (" + fullUrl + ")")
                            : IntegrationHttpError.FromStatus(PARTNER, fullUrl, this.LastHttpStatus, resp.ReasonPhrase, responseData);
                        return false;
                    }

                    try
                    {
                        result = JsonConvert.DeserializeObject<MBBDeleteQrResultTDO>(responseData);
                    }
                    catch (Exception exParse)
                    {
                        this.LastError = resp.IsSuccessStatusCode
                            ? IntegrationHttpError.ParseError(PARTNER, fullUrl, responseData, exParse)
                            : IntegrationHttpError.FromStatus(PARTNER, fullUrl, this.LastHttpStatus, resp.ReasonPhrase, responseData);
                        throw;
                    }
                    if (result == null)
                    {
                        this.LastError = IntegrationHttpError.ParseError(PARTNER, fullUrl, responseData, null);
                        return false;
                    }
                    this.LastErrorCode = result.errorCode;
                    this.LastErrorDesc = result.errorDesc != null ? Convert.ToString(result.errorDesc) : null;
                    return true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(string.Format("MBB VietQR DeleteQR loi. clientMessageId={0}, TRANS_REQ_CODE={1}, StatusCode={2}, responseData={3}",
                    clientMessageId, transReqCode, this.LastHttpStatus, responseData));
                LogSystem.Error(ex);
                if (this.LastError == null)
                {
                    this.LastError = IntegrationHttpError.WrapCall(ex, PARTNER, fullUrl);
                }
                return false;
            }
        }

        /// <summary>
        /// Ket qua huy thanh cong: errorCode = 000 va data.isSuccess = true
        /// (chap nhan ca bool true lan chuoi "true"/"True").
        /// </summary>
        internal static bool IsDeleteSuccess(MBBDeleteQrResultTDO result)
        {
            return result != null
                && result.errorCode == BankUtil.MBB_DELETE_QR__SUCCESS
                && result.data != null
                && result.data.isSuccess != null
                && string.Equals(Convert.ToString(result.data.isSuccess), "true", StringComparison.OrdinalIgnoreCase);
        }

        private static string MaskQr(string qr)
        {
            if (string.IsNullOrWhiteSpace(qr))
            {
                return "";
            }
            return qr.Length <= 20 ? qr : qr.Substring(qr.Length - 20);
        }

        #endregion
    }
}
