using Inventec.Common.Logging;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.Config;
using MOS.SDO;
using Newtonsoft.Json;
using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;

namespace MOS.MANAGER.CongMuaSam
{
    /// <summary>
    /// Ket qua 1 lan goi Cong mua sam. Connected = false: khong ket noi duoc, qua thoi gian cho, loi 5xx, 401
    /// hoac phan hoi khong doc duoc (Tai lieu API v0.3 muc 5.3).
    /// </summary>
    class CmsCallResult<T>
    {
        public bool Connected { get; set; }
        public T Data { get; set; }
        public string Error { get; set; }
    }

    /// <summary>
    /// Goi Cong mua sam: 6.3 kiem tra trang thai chung tu, 6.4 huy chung tu.
    /// Khoa X-API-Key lay tu Web.config (MOS.CONG_MUA_SAM.OutboundApiKey), khong ghi log.
    /// </summary>
    class CongMuaSamApiClient
    {
        private const string STATUS_API = "api/his-integration/receipts/status";
        private const string DELETE_API = "api/his-integration/receipts/delete";
        private const int MAX_LOG_LENGTH = 2000;

        /// <summary>vCong 62522: doi tac dung de gan nguon loi cho thong bao (CmsCallResult.Error la thong bao da phan loai)</summary>
        internal static readonly IntegrationPartner PARTNER = IntegrationPartner.Other("Cổng mua sắm");

        /// <summary>vCong 62522: chen cau nghiep vu vao sau nhan "[...] " cua thong bao da dung</summary>
        internal static string InsertHeadline(string built, string headline)
        {
            if (String.IsNullOrWhiteSpace(built) || String.IsNullOrWhiteSpace(headline)) return built;
            int i = built.IndexOf("] ", StringComparison.Ordinal);
            if (i < 0 || !built.StartsWith("[")) return headline + ": " + built;
            return built.Substring(0, i + 2) + headline.Trim().TrimEnd('.') + ". " + built.Substring(i + 2);
        }

        static CongMuaSamApiClient()
        {
            try
            {
                //.NET Framework 4.5 mac dinh chua bat TLS 1.2
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        /// <summary>6.3 GET /api/his-integration/receipts/status?receiptNumber=&amp;receiptType=</summary>
        internal CmsCallResult<CmsReceiptStatusTDO> GetStatus(string receiptNumber, string receiptType)
        {
            string api = STATUS_API + "?receiptNumber=" + Uri.EscapeDataString(receiptNumber ?? "")
                + "&receiptType=" + Uri.EscapeDataString(receiptType ?? "");
            return this.Send<CmsReceiptStatusTDO>(HttpMethod.Get, api, null);
        }

        /// <summary>6.4 POST /api/his-integration/receipts/delete</summary>
        internal CmsCallResult<CmsReceiptDeleteResultTDO> Delete(CmsReceiptDeleteSDO data)
        {
            return this.Send<CmsReceiptDeleteResultTDO>(HttpMethod.Post, DELETE_API, data);
        }

        private CmsCallResult<T> Send<T>(HttpMethod method, string api, object data) where T : class
        {
            CmsCallResult<T> result = new CmsCallResult<T>();
            string baseUrl = HisCongMuaSamCFG.BASE_URL;
            if (String.IsNullOrWhiteSpace(baseUrl))
            {
                //vCong 62522: Error la thong bao da phan loai nguon loi (man hinh hien nguyen van)
                result.Error = IntegrationErrorMessage.ConfigError(PARTNER, "Chưa cấu hình địa chỉ Cổng mua sắm (MOS.CONG_MUA_SAM.BASE_URL)");
                LogSystem.Warn("CongMuaSam: " + result.Error);
                return result;
            }
            //Dia chi dua vao thong bao: bo query
            string url = baseUrl.Trim().TrimEnd('/') + "/" + (api.IndexOf('?') >= 0 ? api.Substring(0, api.IndexOf('?')) : api);
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(baseUrl.Trim().TrimEnd('/') + "/");
                    client.Timeout = TimeSpan.FromSeconds(HisCongMuaSamCFG.TIMEOUT_SECONDS);
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    string key = HisCongMuaSamCFG.OUTBOUND_API_KEY;
                    if (!String.IsNullOrWhiteSpace(key))
                    {
                        client.DefaultRequestHeaders.TryAddWithoutValidation("X-API-Key", key.Trim());
                    }

                    HttpRequestMessage request = new HttpRequestMessage(method, api);
                    string json = null;
                    if (data != null)
                    {
                        json = JsonConvert.SerializeObject(data);
                        request.Content = new StringContent(json, Encoding.UTF8, "application/json");
                    }
                    LogSystem.Info(String.Format("CongMuaSam: {0} {1}{2}. Data: {3}", method, client.BaseAddress, api, json));

                    HttpResponseMessage response = client.SendAsync(request).Result;
                    string body = response.Content != null ? response.Content.ReadAsStringAsync().Result : null;
                    LogSystem.Info(String.Format("CongMuaSam: ket qua {0}. Body: {1}", (int)response.StatusCode, Truncate(body)));

                    int code = (int)response.StatusCode;
                    if (response.StatusCode == HttpStatusCode.Unauthorized || code >= 500)
                    {
                        //vCong 62522: 401 = khoa X-API-Key cau hinh (MOS.CONG_MUA_SAM.OutboundApiKey), 5xx = phia Cong mua sam
                        result.Error = IntegrationErrorMessage.FromException(IntegrationHttpError.FromStatus(PARTNER, url, code, response.ReasonPhrase, body), PARTNER, null);
                        return result;
                    }

                    T parsed = null;
                    Exception parseEx = null;
                    try
                    {
                        parsed = String.IsNullOrWhiteSpace(body) ? null : JsonConvert.DeserializeObject<T>(body);
                    }
                    catch (Exception ex)
                    {
                        LogSystem.Warn("CongMuaSam: khong doc duoc phan hoi. " + ex.Message);
                        parseEx = ex;
                    }
                    if (parsed == null)
                    {
                        //vCong 62522: HTTP khong thanh cong (404 = dia chi cau hinh...) hoac 2xx nhung noi dung khong doc duoc (phia Cong mua sam)
                        result.Error = response.IsSuccessStatusCode
                            ? IntegrationErrorMessage.FromException(IntegrationHttpError.ParseError(PARTNER, url, body, parseEx), PARTNER, null)
                            : IntegrationErrorMessage.FromException(IntegrationHttpError.FromStatus(PARTNER, url, code, response.ReasonPhrase, body), PARTNER, null);
                        return result;
                    }
                    result.Connected = true;
                    result.Data = parsed;
                    return result;
                }
            }
            catch (Exception ex)
            {
                // Khong ket noi duoc / qua thoi gian cho (TaskCanceledException trong AggregateException)
                Exception inner = ex is AggregateException && ex.InnerException != null ? ex.InnerException : ex;
                LogSystem.Warn("CongMuaSam: khong goi duoc Cong mua sam. " + inner.GetType().Name + ": " + inner.Message);
                //vCong 62522: phan loai: ket noi / het thoi gian cho / dia chi cau hinh sai...
                result.Error = IntegrationErrorMessage.FromException(IntegrationHttpError.WrapCall(ex, PARTNER, url), PARTNER, null);
                return result;
            }
        }

        private static string Truncate(string s)
        {
            if (s == null || s.Length <= MAX_LOG_LENGTH) return s;
            return s.Substring(0, MAX_LOG_LENGTH) + "...";
        }
    }
}
