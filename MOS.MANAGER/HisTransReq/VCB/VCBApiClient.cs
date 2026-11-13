using Inventec.Common.Logging;
using Inventec.Core;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.HisTransReq.QrPayment;
using MOS.TDO;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;

namespace MOS.MANAGER.HisTransReq.VCB
{
    /// <summary>
    /// Bao goi HTTP toi Vietcombank Acquirer Hub (chieu HIS -> VCB).
    /// Moi phuong thuc tra ve true/false, chi tiet loi ghi log. Ket qua nghiep vu (code) do caller kiem tra.
    /// </summary>
    internal class VCBApiClient : BusinessBase
    {
        /// <summary>HTTP status cua lan goi gan nhat. Bang 0 neu khong goi duoc.</summary>
        internal int LastHttpCode { get; private set; }

        /// <summary>
        /// vCong 62522: ly do that bai cua lan goi gan nhat, da gan nguon loi (IntegrationException hoac exception goc).
        /// Null neu lan goi gan nhat thanh cong. Caller dung IntegrationErrorUtil.SetException(param, en, VCBApiClient.PARTNER, LastError)
        /// de bao cho nguoi dung (kiem tra LastErrorReported truoc de khong bao 2 lan).
        /// </summary>
        internal Exception LastError { get; private set; }

        /// <summary>
        /// vCong 62522: true neu client DA dua thong bao loi (co nguon loi) vao param cho lan goi gan nhat
        /// (hien chi khi lay token that bai - giu nhu cu la client tu bao HisTransReq_LayTokenVCBThatBai). Caller khong bao them.
        /// </summary>
        internal bool LastErrorReported { get; private set; }

        internal static readonly IntegrationPartner PARTNER = IntegrationPartner.Bank("Vietcombank");

        internal VCBApiClient(CommonParam param)
            : base(param)
        {
        }

        #region API

        /// <summary>3.2 Lay access token (x-www-form-urlencoded). Khong dung cache - cache nam o VCBUtil.</summary>
        internal bool GetToken(ref VCBTokenTDO result)
        {
            LastError = null;
            LastErrorReported = false;
            string tokenUrl = FullUrl(BankUtil.VCBUrlToken);
            try
            {
                Dictionary<string, string> body = new Dictionary<string, string>();
                body.Add("grant_type", BankUtil.VCB_ACQ_GRANT_TYPE);
                body.Add("client_id", BankUtil.VCBClientId);
                body.Add("client_secret", BankUtil.VCBClientSecret);

                using (HttpClient client = CreateClient())
                {
                    HttpResponseMessage resp = client.PostAsync(BankUtil.VCBUrlToken, new FormUrlEncodedContent(body)).Result;
                    LastHttpCode = (int)resp.StatusCode;
                    string raw = resp.Content.ReadAsStringAsync().Result;
                    if (!resp.IsSuccessStatusCode)
                    {
                        LogSystem.Error(string.Format("VCB ACQHUB: lay token that bai. url={0} http={1} response={2}", BankUtil.VCBUrlToken, LastHttpCode, raw));
                        LastError = IntegrationHttpError.FromStatus(PARTNER, tokenUrl, LastHttpCode, resp.ReasonPhrase, raw);
                        return false;
                    }
                    try
                    {
                        result = JsonConvert.DeserializeObject<VCBTokenTDO>(raw);
                    }
                    catch (Exception exParse)
                    {
                        //Khong dua noi dung phan hoi vao thong bao vi co the chua token
                        LastError = new IntegrationException(ErrorSource.Partner, PARTNER, "Phản hồi lấy token của Vietcombank không đúng định dạng (" + exParse.Message + ")", exParse);
                        throw;
                    }
                    if (result == null)
                    {
                        LastError = IntegrationHttpError.NoResponse(PARTNER, "lấy token (" + tokenUrl + ")");
                    }
                    return result != null;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error("VCB ACQHUB: loi khi lay token. url=" + BankUtil.VCBUrlToken);
                LogSystem.Error(ex);
                if (LastError == null)
                {
                    LastError = IntegrationHttpError.WrapCall(ex, PARTNER, tokenUrl);
                }
                return false;
            }
        }

        /// <summary>3.3 Khoi tao thanh toan - sinh ma QR</summary>
        internal bool Initialize(VCBAcqInitializeTDO body, ref VCBAcqInitializeResultTDO result)
        {
            return Post(VCBUtil.BuildUrl(BankUtil.VCBAcqUrlInitialize, body.partnerCode), body, ref result);
        }

        /// <summary>3.5 Huy hoa don thanh toan</summary>
        internal bool CancelInvoice(VCBAcqCancelInvoiceTDO body, ref VCBAcqCancelInvoiceResultTDO result)
        {
            return Post(VCBUtil.BuildUrl(BankUtil.VCBAcqUrlCancelInvoice, body.partnerCode), body, ref result);
        }

        /// <summary>3.8 Truy van thong tin tinh trang hoa don</summary>
        internal bool Inquiry(VCBAcqInquiryTDO body, ref VCBAcqInquiryResultTDO result)
        {
            return Post(VCBUtil.BuildUrl(BankUtil.VCBAcqUrlInquiry, body.partnerCode), body, ref result);
        }

        #endregion

        #region Ha tang

        private HttpClient CreateClient()
        {
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri(BankUtil.VCBBaseURI);
            client.Timeout = TimeSpan.FromSeconds(VCBUtil.TimeoutSecond);
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            return client;
        }

        /// <summary>BaseURI + duong dan API de hien thi trong thong bao loi.</summary>
        private static string FullUrl(string path)
        {
            if (string.IsNullOrWhiteSpace(BankUtil.VCBBaseURI) || string.IsNullOrWhiteSpace(path) || path.StartsWith("http", StringComparison.OrdinalIgnoreCase)) return path;
            return BankUtil.VCBBaseURI.TrimEnd('/') + "/" + path.TrimStart('/');
        }

        /// <summary>Goi API co xac thuc Bearer. HTTP 401 thi lay token moi va thu lai DUNG 1 lan.</summary>
        private bool Post<TReq, TRes>(string url, TReq body, ref TRes result) where TRes : class
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                LogSystem.Error("VCB ACQHUB: chua cau hinh duong dan API (MOS.MANAGER.Vietcombank.AcqHub.*)");
                LastError = new IntegrationException(ErrorSource.Config, PARTNER,
                    "Chưa khai báo đường dẫn API Vietcombank ACQHUB trong web.config của MOS (MOS.MANAGER.Vietcombank.AcqHub.UrlInitialize / UrlCancelInvoice / UrlInquiry)");
                LastErrorReported = false;
                return false;
            }

            if (PostOnce(url, body, ref result))
            {
                return true;
            }
            if (LastHttpCode == (int)HttpStatusCode.Unauthorized)
            {
                LogSystem.Warn("VCB ACQHUB: token khong hop le (HTTP 401), lay token moi va thu lai 1 lan. url=" + url);
                VCBUtil.InvalidateToken();
                return PostOnce(url, body, ref result);
            }
            return false;
        }

        private bool PostOnce<TReq, TRes>(string url, TReq body, ref TRes result) where TRes : class
        {
            LastHttpCode = 0;
            LastError = null;
            LastErrorReported = false;
            Stopwatch sw = Stopwatch.StartNew();
            string json = null;
            string raw = null;
            string fullUrl = FullUrl(url);
            try
            {
                Exception tokenError = null;
                string accessToken = VCBUtil.GetAccessToken(param, ref tokenError);
                if (string.IsNullOrWhiteSpace(accessToken))
                {
                    //vCong 62522: van bao HisTransReq_LayTokenVCBThatBai nhu cu nhung kem nguon loi va ly do
                    LastError = tokenError ?? IntegrationHttpError.NoResponse(PARTNER, "lấy token");
                    SetTokenError(param, LibraryMessage.Message.Enum.HisTransReq_LayTokenVCBThatBai, PARTNER, tokenError);
                    LastErrorReported = true;
                    return false;
                }

                json = JsonConvert.SerializeObject(body);
                LogSystem.Info("VCB ACQHUB request. url=" + url + " body=" + json);

                using (HttpClient client = CreateClient())
                {
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                    HttpResponseMessage resp = client.PostAsync(url, new StringContent(json, Encoding.UTF8, "application/json")).Result;
                    LastHttpCode = (int)resp.StatusCode;
                    raw = resp.Content.ReadAsStringAsync().Result;
                    LogSystem.Info(string.Format("VCB ACQHUB response. url={0} http={1} time={2}ms body={3}", url, LastHttpCode, sw.ElapsedMilliseconds, raw));

                    if (!resp.IsSuccessStatusCode && string.IsNullOrWhiteSpace(raw))
                    {
                        LastError = IntegrationHttpError.FromStatus(PARTNER, fullUrl, LastHttpCode, resp.ReasonPhrase, raw);
                        return false;
                    }
                    if (string.IsNullOrWhiteSpace(raw) || !(raw.TrimStart().StartsWith("{")))
                    {
                        LogSystem.Error(string.Format("VCB ACQHUB: phan hoi khong phai JSON. url={0} http={1}. Kiem tra BaseURI/duong dan API/whitelist IP.", url, LastHttpCode));
                        LastError = resp.IsSuccessStatusCode
                            ? (Exception)IntegrationHttpError.ParseError(PARTNER, fullUrl, raw, null)
                            : IntegrationHttpError.FromStatus(PARTNER, fullUrl, LastHttpCode, resp.ReasonPhrase, raw);
                        return false;
                    }
                    result = JsonConvert.DeserializeObject<TRes>(raw);
                    if (result == null)
                    {
                        LastError = IntegrationHttpError.ParseError(PARTNER, fullUrl, raw, null);
                    }
                    else if (!resp.IsSuccessStatusCode)
                    {
                        LastError = IntegrationHttpError.FromStatus(PARTNER, fullUrl, LastHttpCode, resp.ReasonPhrase, raw);
                    }
                    return result != null && resp.IsSuccessStatusCode;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(string.Format("VCB ACQHUB: loi khi goi API. url={0} time={1}ms request={2} response={3}", url, sw.ElapsedMilliseconds, json, raw));
                LogSystem.Error(ex);
                LastError = ex is JsonException
                    ? (Exception)IntegrationHttpError.ParseError(PARTNER, fullUrl, raw, ex)
                    : IntegrationHttpError.WrapCall(ex, PARTNER, fullUrl);
                return false;
            }
        }

        /// <summary>
        /// vCong 62522: lay token that bai. HTTP 400/401/403 hoac khong ro ly do → loi dang nhap (ClientId/ClientSecret cau hinh tai vien);
        /// con lai (mat ket noi, VCB loi 5xx, phan hoi sai dinh dang) giu nguon loi da phan loai.
        /// </summary>
        internal static void SetTokenError(CommonParam param, LibraryMessage.Message.Enum en, IntegrationPartner partner, Exception tokenError)
        {
            IntegrationException known = tokenError as IntegrationException;
            if (tokenError == null || (known != null && (known.StatusCode == 400 || known.StatusCode == 401 || known.StatusCode == 403)))
            {
                IntegrationErrorUtil.SetLoginError(param, en, partner, tokenError != null ? tokenError.Message : null);
            }
            else
            {
                IntegrationErrorUtil.SetException(param, en, partner, tokenError);
            }
        }

        #endregion
    }
}
