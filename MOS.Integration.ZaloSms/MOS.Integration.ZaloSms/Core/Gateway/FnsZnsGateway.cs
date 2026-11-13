using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace MOS.Integration.ZaloSms.Gateway
{
    /// <summary>
    /// FNS ZNS gateway (FPT Telecom). API docs: api-fns-zns (FNS API).
    /// Endpoints:
    ///   POST {BASE_URL}/api/send-message
    ///   GET  {BASE_URL}:8089/api/zns-templates?page=N
    /// Headers: app-id, secret-key.
    /// </summary>
    public class FnsZnsGateway : IZaloMessageGateway, IDisposable
    {
        private const int DEFAULT_TIMEOUT_SECONDS = 30;
        private const int TEMPLATE_PAGE_LIMIT = 20;

        private readonly FnsZnsOptions _options;
        private readonly IZaloLogger _logger;
        private readonly IPhoneValidator _phoneValidator;
        private readonly JavaScriptSerializer _serializer;
        private readonly HttpClient _sendClient;
        private readonly HttpClient _templateClient;
        private bool _disposed;

        public FnsZnsGateway(FnsZnsOptions options, IZaloLogger logger)
        {
            if (options == null) throw new ArgumentNullException("options");
            if (string.IsNullOrWhiteSpace(options.AppId)) throw new ZaloConfigException("FnsZnsOptions.AppId is required");
            if (string.IsNullOrWhiteSpace(options.SecretKey)) throw new ZaloConfigException("FnsZnsOptions.SecretKey is required");

            // FPT FNS chỉ chấp nhận TLS 1.2; .NET Framework mặc định có thể chưa bật nên thêm vào (không xóa giao thức đang có).
            System.Net.ServicePointManager.SecurityProtocol |= System.Net.SecurityProtocolType.Tls12;

            _options = options;
            _logger = logger ?? new ZaloLogger();
            _phoneValidator = new PhoneValidator();
            _serializer = new JavaScriptSerializer();

            int timeoutSeconds = options.TimeoutSeconds > 0 ? options.TimeoutSeconds : DEFAULT_TIMEOUT_SECONDS;

            string sendBase = string.IsNullOrWhiteSpace(options.BaseUrl) ? "https://api-fns.fpt.work" : options.BaseUrl.TrimEnd('/');
            _sendClient = new HttpClient();
            _sendClient.BaseAddress = new Uri(sendBase + "/");
            _sendClient.Timeout = TimeSpan.FromSeconds(timeoutSeconds);

            // FNS doc lists template-management endpoints on port 8089
            string templateBase = string.IsNullOrWhiteSpace(options.TemplateBaseUrl) ? AppendPort(sendBase, 8089) : options.TemplateBaseUrl.TrimEnd('/');
            _templateClient = new HttpClient();
            _templateClient.BaseAddress = new Uri(templateBase + "/");
            _templateClient.Timeout = TimeSpan.FromSeconds(timeoutSeconds);
        }

        public async Task<SendMessageResponse> SendMessageAsync(SendMessageRequest request)
        {
            if (request == null) throw new ZaloSmsException("Request cannot be null");
            if (string.IsNullOrWhiteSpace(request.PhoneNumber)) throw new ZaloSmsException("Phone number is required");
            if (string.IsNullOrWhiteSpace(request.TemplateId)) throw new ZaloSmsException("TemplateId is required");
            if (!_phoneValidator.ValidateFormat(request.PhoneNumber)) throw new ZaloSmsException("Invalid phone format");

            string phone = _phoneValidator.NormalizePhoneNumber(request.PhoneNumber);
            if (string.IsNullOrEmpty(request.Id)) request.Id = Guid.NewGuid().ToString();

            int templateId;
            if (!int.TryParse(request.TemplateId, out templateId))
            {
                throw new ZaloSmsException("FNS template_id must be an integer");
            }

            var payload = new Dictionary<string, object>();
            payload["phone"] = phone;
            payload["template_id"] = templateId;
            payload["template_data"] = request.TemplateData ?? new Dictionary<string, string>();
            payload["sending_mode"] = _options.SendingMode > 0 ? _options.SendingMode : 1; // 1 = không vượt tag 3 (mặc định)
            payload["failover"] = 0;
            payload["ref_id"] = request.Id;

            _logger.LogInfo("FNS send-message. RefId=" + request.Id + ", Phone=" + phone + ", TemplateId=" + templateId);

            IDictionary<string, object> apiResponse = await PostJsonAsync(_sendClient, "api/send-message", payload).ConfigureAwait(false);

            SendMessageResponse response = new SendMessageResponse();
            response.Id = request.Id;
            response.SentTime = DateTime.Now;

            string code = GetString(apiResponse, "code");
            string message = GetString(apiResponse, "message");
            response.ErrorCode = code;
            response.ErrorMessage = message;

            // FNS doc: code = 1 on success (positive values success, negative = error)
            int parsedCode;
            response.Success = int.TryParse(code, out parsedCode) && parsedCode >= 1;
            response.ChannelUsed = response.Success ? "ZALO_FNS" : "NONE";

            if (response.Success)
            {
                IDictionary<string, object> data = null;
                object dataObj;
                if (apiResponse.TryGetValue("data", out dataObj))
                {
                    data = dataObj as IDictionary<string, object>;
                }
                if (data != null)
                {
                    string msgId = GetString(data, "message_id");
                    if (!string.IsNullOrEmpty(msgId)) response.Id = msgId;
                }
            }

            _logger.LogInfo("FNS send-message result. Success=" + response.Success + ", Code=" + response.ErrorCode + ", Msg=" + response.ErrorMessage);
            return response;
        }

        public async Task<GetTemplatesResponse> GetTemplatesAsync(string oaId)
        {
            // FNS endpoint is per app-id, not per OA. oaId parameter is ignored but kept for interface parity.
            GetTemplatesResponse result = new GetTemplatesResponse();

            int page = 1;
            int safetyLimit = TEMPLATE_PAGE_LIMIT;
            while (page <= safetyLimit)
            {
                IDictionary<string, object> apiResponse = await GetJsonAsync(_templateClient, "api/zns-templates?page=" + page).ConfigureAwait(false);

                int status;
                int.TryParse(GetString(apiResponse, "status"), out status);
                if (status < 1)
                {
                    result.Success = false;
                    result.ErrorCode = GetString(apiResponse, "status");
                    result.Message = GetString(apiResponse, "message");
                    return result;
                }

                object dataObj;
                if (apiResponse.TryGetValue("data", out dataObj))
                {
                    IList list = dataObj as IList;
                    if (list != null)
                    {
                        foreach (object item in list)
                        {
                            IDictionary<string, object> dict = item as IDictionary<string, object>;
                            if (dict == null) continue;
                            ZaloTemplate t = new ZaloTemplate();
                            int idVal;
                            int.TryParse(GetString(dict, "id"), out idVal);
                            t.TemplateId = idVal;
                            t.Content = GetString(dict, "name");
                            // Làm giàu thêm nội dung + chất lượng từ API chi tiết template (best-effort).
                            await EnrichTemplateDetailAsync(t).ConfigureAwait(false);
                            result.Templates.Add(t);
                        }
                    }
                }

                int currentPage = 0;
                int lastPage = 0;
                int.TryParse(GetString(apiResponse, "current_page"), out currentPage);
                int.TryParse(GetString(apiResponse, "last_page"), out lastPage);
                if (currentPage <= 0 || lastPage <= 0 || currentPage >= lastPage) break;
                page = currentPage + 1;
            }

            result.Success = true;
            result.ErrorCode = "1";
            return result;
        }

        /// <summary>
        /// Gọi API chi tiết template (GET api/zns-templates/{id}) để lấy templateContent + templateQuality,
        /// gán vào ZaloTemplate (Param = nội dung, Quality = chất lượng). Best-effort: lỗi 1 template
        /// không làm hỏng cả danh sách.
        /// </summary>
        private async Task EnrichTemplateDetailAsync(ZaloTemplate t)
        {
            if (t == null || t.TemplateId <= 0) return;
            try
            {
                IDictionary<string, object> resp = await GetJsonAsync(_templateClient, "api/zns-templates/" + t.TemplateId).ConfigureAwait(false);

                int status;
                int.TryParse(GetString(resp, "status"), out status);
                if (status < 1) return;

                object dataObj;
                if (!resp.TryGetValue("data", out dataObj)) return;
                IDictionary<string, object> data = dataObj as IDictionary<string, object>;
                if (data == null) return;

                t.Param = GetString(data, "templateContent");
                t.Quality = GetString(data, "templateQuality");
            }
            catch (Exception ex)
            {
                _logger.LogError("FNS get template detail failed for id=" + t.TemplateId + ": " + ex.Message, ex);
            }
        }

        private async Task<IDictionary<string, object>> PostJsonAsync(HttpClient client, string relativeUrl, IDictionary<string, object> payload)
        {
            string json = _serializer.Serialize(payload);
            HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Post, relativeUrl);
            req.Content = new StringContent(json, Encoding.UTF8, "application/json");
            ApplyHeaders(req);
            return await SendAndReadAsync(client, req, relativeUrl).ConfigureAwait(false);
        }

        private async Task<IDictionary<string, object>> GetJsonAsync(HttpClient client, string relativeUrl)
        {
            HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Get, relativeUrl);
            ApplyHeaders(req);
            return await SendAndReadAsync(client, req, relativeUrl).ConfigureAwait(false);
        }

        private void ApplyHeaders(HttpRequestMessage req)
        {
            req.Headers.Add("app-id", _options.AppId);
            req.Headers.Add("secret-key", _options.SecretKey);
            req.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        private async Task<IDictionary<string, object>> SendAndReadAsync(HttpClient client, HttpRequestMessage req, string relativeUrl)
        {
            HttpResponseMessage response = null;
            string responseContent = null;
            try
            {
                response = await client.SendAsync(req).ConfigureAwait(false);
                responseContent = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                _logger.LogError("FNS HTTP error calling " + relativeUrl + ": " + ex.Message, ex);
                throw new ZaloSmsException("HTTP error when calling FNS API", ex);
            }

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("FNS API HTTP status " + response.StatusCode + " for " + relativeUrl + ". Body: " + responseContent, null);
            }

            try
            {
                object deserialized = _serializer.DeserializeObject(responseContent);
                IDictionary<string, object> dict = deserialized as IDictionary<string, object>;
                if (dict == null) throw new ZaloSmsException("Unexpected JSON response format from FNS API");
                return dict;
            }
            catch (ZaloSmsException) { throw; }
            catch (Exception ex)
            {
                _logger.LogError("FNS JSON parse error: " + ex.Message + ". Body: " + responseContent, ex);
                throw new ZaloSmsException("Failed to parse JSON response from FNS API", ex);
            }
        }

        private static string GetString(IDictionary<string, object> dict, string key)
        {
            if (dict == null) return null;
            object value;
            if (!dict.TryGetValue(key, out value) || value == null) return null;
            return value as string ?? Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture);
        }

        private static string AppendPort(string baseUrl, int port)
        {
            try
            {
                Uri u = new Uri(baseUrl);
                // Replace port: build new URI with explicit port
                UriBuilder b = new UriBuilder(u);
                b.Port = port;
                return b.Uri.ToString().TrimEnd('/');
            }
            catch
            {
                return baseUrl;
            }
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            if (_sendClient != null) _sendClient.Dispose();
            if (_templateClient != null) _templateClient.Dispose();
        }
    }

    /// <summary>
    /// FNS ZNS connection options. AppId + SecretKey are required. BaseUrl defaults to https://api-fns.fpt.work.
    /// </summary>
    public class FnsZnsOptions
    {
        public string AppId { get; set; }
        public string SecretKey { get; set; }
        public string BaseUrl { get; set; }
        public string TemplateBaseUrl { get; set; }
        public int TimeoutSeconds { get; set; }
        /// <summary>1 = không gửi vượt tag 3 (mặc định), 3 = gửi vượt tag 3.</summary>
        public int SendingMode { get; set; }

        public FnsZnsOptions()
        {
            BaseUrl = "https://api-fns.fpt.work";
            TimeoutSeconds = 30;
            SendingMode = 1;
        }
    }
}
