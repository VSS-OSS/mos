using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace MOS.Integration.ZaloSms.Gateway
{
    /// <summary>
    /// Zenify ZNS gateway (cổng quản trị msghub.zenify.vn). Tài liệu: "Hướng dẫn tích hợp gửi ZNS" trên cổng msghub (13/10/2026).
    /// Endpoint: POST {BASE_URL}/{SEND_PATH}, mặc định https://api-msghub.zenify.vn/v1/zalo/send-zns. Headers: api-key, api-secret.
    /// Khác OneSMS/FNS:
    ///   - Không có API liệt kê mẫu tin: danh sách mẫu lấy từ cấu hình (ZenifyZnsOptions.Templates).
    ///   - Thành công trả data.tracking_id (mã tin của Zenify); "thành công" chỉ có nghĩa Zenify đã nhận yêu cầu.
    ///   - Câu lỗi nằm ở data.message (bản API cũ để ở message tầng ngoài); mã HTTP thay đổi giữa các phiên bản
    ///     nên luôn đọc thân phản hồi, không suy kết quả từ mã HTTP.
    /// Hết thời gian chờ / không kết nối được / số điện thoại sai đều trả về SendMessageResponse thất bại
    /// (có ErrorCode riêng), không ném lỗi, không tự gửi lại (tin ZNS tính phí, Zenify không chống trùng).
    /// </summary>
    public class ZenifyZnsGateway : IZaloMessageGateway, IDisposable
    {
        public const string ERROR_INVALID_PHONE = "INVALID_PHONE";
        public const string ERROR_TIMEOUT = "TIMEOUT";
        public const string ERROR_CONNECT = "CONNECT_ERROR";
        public const string ERROR_UNKNOWN_SHAPE = "UNKNOWN_SHAPE";
        public const string ERROR_NO_TEMPLATE = "NO_TEMPLATE";

        private const string LOG_PREFIX = "[ZENIFY_ZNS]";
        private const int DEFAULT_TIMEOUT_SECONDS = 30;
        private const int MAX_MESSAGE_LENGTH = 500;

        private readonly ZenifyZnsOptions _options;
        private readonly string _sendPath;
        private readonly IZaloLogger _logger;
        private readonly IPhoneValidator _phoneValidator;
        private readonly JavaScriptSerializer _serializer;
        private readonly HttpClient _client;
        private bool _disposed;

        public ZenifyZnsGateway(ZenifyZnsOptions options, IZaloLogger logger)
        {
            if (options == null) throw new ArgumentNullException("options");
            if (string.IsNullOrWhiteSpace(options.ApiKey)) throw new ZaloConfigException("ZenifyZnsOptions.ApiKey is required");
            if (string.IsNullOrWhiteSpace(options.ApiSecret)) throw new ZaloConfigException("ZenifyZnsOptions.ApiSecret is required");
            if (string.IsNullOrWhiteSpace(options.OaId)) throw new ZaloConfigException("ZenifyZnsOptions.OaId is required");

            // Máy chủ Zenify yêu cầu TLS 1.2; bật thêm cho .NET Framework (không xóa giao thức đang có).
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;

            _options = options;
            _logger = logger ?? new ZaloLogger();
            _phoneValidator = new PhoneValidator();
            _serializer = new JavaScriptSerializer();

            string baseUrl = string.IsNullOrWhiteSpace(options.BaseUrl) ? ZenifyZnsOptions.DEFAULT_BASE_URL : options.BaseUrl.Trim().TrimEnd('/');
            _client = new HttpClient();
            _client.BaseAddress = new Uri(baseUrl + "/");
            _client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds > 0 ? options.TimeoutSeconds : DEFAULT_TIMEOUT_SECONDS);

            // Đường dẫn tương đối với BASE_URL (bỏ dấu / đầu để không mất phần đường dẫn nằm trong BASE_URL).
            _sendPath = string.IsNullOrWhiteSpace(options.SendPath) ? ZenifyZnsOptions.DEFAULT_SEND_PATH : options.SendPath.Trim().TrimStart('/');
        }

        public async Task<SendMessageResponse> SendMessageAsync(SendMessageRequest request)
        {
            if (request == null) throw new ZaloSmsException("Request cannot be null");
            if (string.IsNullOrWhiteSpace(request.TemplateId)) throw new ZaloSmsException("TemplateId is required");
            if (string.IsNullOrEmpty(request.Id)) request.Id = Guid.NewGuid().ToString();

            SendMessageResponse response = new SendMessageResponse();
            response.Id = request.Id;
            response.SentTime = DateTime.Now;
            response.ChannelUsed = "NONE";

            // Mã mẫu của Zenify giữ nguyên dạng chuỗi (khác FNS phải ép sang số).
            string templateId = request.TemplateId.Trim();
            string phone = FormatPhone(request.PhoneNumber);
            if (phone == null)
            {
                _logger.LogWarning(LOG_PREFIX + " SKIP ref=" + request.Id + ", phone=" + MaskPhone(request.PhoneNumber) + ", template=" + templateId + ", code=" + ERROR_INVALID_PHONE);
                return Fail(response, ERROR_INVALID_PHONE, "Số điện thoại không hợp lệ: " + request.PhoneNumber);
            }

            Dictionary<string, object> payload = new Dictionary<string, object>();
            payload["from"] = _options.OaId.Trim();
            payload["to"] = phone;
            payload["template_id"] = templateId;
            payload["template_data"] = request.TemplateData ?? new Dictionary<string, string>();
            if (_options.Dlr == 1) payload["dlr"] = 1;

            // Không ghi log khóa bí mật và giá trị tham số mẫu.
            _logger.LogInfo(LOG_PREFIX + " SEND ref=" + request.Id + ", phone=" + MaskPhone(phone) + ", template=" + templateId);

            Stopwatch watch = Stopwatch.StartNew();
            int httpCode = 0;
            string body = null;
            try
            {
                using (HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Post, _sendPath))
                {
                    req.Content = new StringContent(_serializer.Serialize(payload), Encoding.UTF8, "application/json");
                    req.Headers.Add("api-key", _options.ApiKey.Trim());
                    req.Headers.Add("api-secret", _options.ApiSecret.Trim());
                    req.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    using (HttpResponseMessage resp = await _client.SendAsync(req).ConfigureAwait(false))
                    {
                        httpCode = (int)resp.StatusCode;
                        body = await resp.Content.ReadAsStringAsync().ConfigureAwait(false);
                    }
                }
            }
            catch (TaskCanceledException)
            {
                // HttpClient báo hết thời gian chờ bằng TaskCanceledException.
                Fail(response, ERROR_TIMEOUT, "Hết thời gian chờ Zenify. Tin có thể đã được nhận, vui lòng kiểm tra trên cổng Zenify trước khi gửi lại");
                LogResult(request.Id, phone, templateId, 0, null, response, watch, null);
                return response;
            }
            catch (HttpRequestException ex)
            {
                Fail(response, ERROR_CONNECT, "Không kết nối được tới Zenify, kiểm tra Internet và TLS 1.2 của máy chủ MOS");
                LogResult(request.Id, phone, templateId, 0, null, response, watch, ex);
                return response;
            }
            catch (WebException ex)
            {
                Fail(response, ERROR_CONNECT, "Không kết nối được tới Zenify, kiểm tra Internet và TLS 1.2 của máy chủ MOS");
                LogResult(request.Id, phone, templateId, 0, null, response, watch, ex);
                return response;
            }

            IDictionary<string, object> json = TryParseObject(body);
            bool? error = json != null ? GetBool(json, "error") : null;
            string status = json != null ? (GetString(json, "status") ?? GetString(json, "statusCode")) : null;

            if (json == null || (!error.HasValue && status == null))
            {
                // Đổi định dạng hoặc máy chủ trung gian trả trang lạ: thà báo lỗi còn hơn đánh dấu đã nhắc sai.
                Fail(response, ERROR_UNKNOWN_SHAPE, "Phản hồi của Zenify không đúng định dạng (HTTP " + httpCode + ")");
                LogResult(request.Id, phone, templateId, httpCode, null, response, watch, null);
                _logger.LogWarning(LOG_PREFIX + " UNKNOWN_SHAPE ref=" + request.Id + ", body=" + Truncate(body, 200));
                return response;
            }

            bool httpOk = httpCode >= 200 && httpCode < 300;
            response.Success = httpOk && error.HasValue && !error.Value;
            // Mã lỗi trả lên FE lấy đúng status của Zenify; thiếu status thì dùng mã HTTP.
            response.ErrorCode = status ?? httpCode.ToString(CultureInfo.InvariantCulture);
            response.ErrorMessage = GetMessage(json);
            if (response.Success)
            {
                response.ChannelUsed = "ZALO_ZENIFY";
                // Mã tin của Zenify (dùng tra cứu với Zenify và đối soát báo cáo giao tin về sau).
                IDictionary<string, object> data = GetData(json);
                string trackingId = data != null ? GetString(data, "tracking_id") : null;
                if (!string.IsNullOrEmpty(trackingId)) response.Id = trackingId;
            }
            else if (string.IsNullOrWhiteSpace(response.ErrorMessage))
            {
                response.ErrorMessage = "Zenify từ chối yêu cầu (status " + response.ErrorCode + ")";
            }

            LogResult(request.Id, phone, templateId, httpCode, status, response, watch, null);
            return response;
        }

        /// <summary>
        /// Zenify không có API liệt kê mẫu tin: trả danh sách mẫu khai trong cấu hình, không gọi ra ngoài.
        /// </summary>
        public Task<GetTemplatesResponse> GetTemplatesAsync(string oaId)
        {
            GetTemplatesResponse result = new GetTemplatesResponse();
            if (_options.Templates != null)
            {
                foreach (ZaloTemplate t in _options.Templates)
                {
                    if (t != null) result.Templates.Add(t);
                }
            }

            result.Success = result.Templates.Count > 0;
            if (!result.Success)
            {
                result.ErrorCode = ERROR_NO_TEMPLATE;
                // JSON mẫu tin sai thì nói rõ nguyên nhân, không báo nhầm "chưa khai báo".
                result.Message = !string.IsNullOrWhiteSpace(_options.TemplatesConfigError)
                    ? _options.TemplatesConfigError
                    : "Chưa khai báo template Zenify (MOS.SMS.ZENIFY_TEMPLATES hoặc MOS.SMS.ZALO_TEMPLATE_IDS)";
            }
            return Task.FromResult(result);
        }

        /// <summary>
        /// Chuẩn hóa về 84xxxxxxxxx bằng PhoneValidator sẵn có rồi đổi theo PhoneFormat ("84" mặc định, "0", "+84").
        /// Trả null nếu số không hợp lệ.
        /// </summary>
        private string FormatPhone(string raw)
        {
            if (!_phoneValidator.ValidateFormat(raw)) return null;
            string normalized = _phoneValidator.NormalizePhoneNumber(raw);
            string format = _options.PhoneFormat == null ? "" : _options.PhoneFormat.Trim();
            if (format == "0") return "0" + normalized.Substring(2);
            if (format == "+84") return "+" + normalized;
            return normalized;
        }

        private void LogResult(string refId, string phone, string templateId, int httpCode, string status, SendMessageResponse response, Stopwatch watch, Exception ex)
        {
            watch.Stop();
            // Thành công thì response.Id đã được thay bằng tracking_id của Zenify.
            string trackingId = response.Id != null && response.Id != refId ? response.Id : "";
            string line = LOG_PREFIX + " RESULT ref=" + refId
                + ", phone=" + MaskPhone(phone)
                + ", template=" + templateId
                + ", http=" + httpCode
                + ", status=" + (status ?? "")
                + ", success=" + response.Success
                + ", code=" + response.ErrorCode
                + ", tracking_id=" + trackingId
                + ", elapsedMs=" + watch.ElapsedMilliseconds;
            if (response.Success)
            {
                _logger.LogInfo(line);
            }
            else if (ex != null)
            {
                _logger.LogError(line + ", msg=" + response.ErrorMessage, ex);
            }
            else
            {
                _logger.LogWarning(line + ", msg=" + response.ErrorMessage);
            }
        }

        private static SendMessageResponse Fail(SendMessageResponse response, string code, string message)
        {
            response.Success = false;
            response.ErrorCode = code;
            response.ErrorMessage = message;
            response.ChannelUsed = "NONE";
            return response;
        }

        private IDictionary<string, object> TryParseObject(string body)
        {
            if (string.IsNullOrWhiteSpace(body)) return null;
            try
            {
                return _serializer.DeserializeObject(body) as IDictionary<string, object>;
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>Nhận error dạng luận lý (true/false), chuỗi ("true"/"false") hoặc số (1/0).</summary>
        private static bool? GetBool(IDictionary<string, object> dict, string key)
        {
            object value;
            if (!dict.TryGetValue(key, out value) || value == null) return null;
            if (value is bool) return (bool)value;
            string s = Convert.ToString(value, CultureInfo.InvariantCulture).Trim();
            if (s.Equals("true", StringComparison.OrdinalIgnoreCase) || s == "1") return true;
            if (s.Equals("false", StringComparison.OrdinalIgnoreCase) || s == "0") return false;
            return null;
        }

        private static string GetString(IDictionary<string, object> dict, string key)
        {
            object value;
            if (!dict.TryGetValue(key, out value) || value == null) return null;
            string s = value as string ?? Convert.ToString(value, CultureInfo.InvariantCulture);
            return string.IsNullOrWhiteSpace(s) ? null : s.Trim();
        }

        private static IDictionary<string, object> GetData(IDictionary<string, object> dict)
        {
            object value;
            return dict.TryGetValue("data", out value) ? value as IDictionary<string, object> : null;
        }

        /// <summary>
        /// Câu thông báo: ưu tiên data.message (API msghub), thiếu thì message tầng ngoài (API cũ).
        /// message có thể là chuỗi hoặc đối tượng (lỗi kiểm tra dữ liệu): đối tượng thì chuyển sang chuỗi JSON. Cắt 500 ký tự.
        /// </summary>
        private string GetMessage(IDictionary<string, object> dict)
        {
            IDictionary<string, object> data = GetData(dict);
            string fromData = data != null ? MessageText(data) : null;
            return !string.IsNullOrWhiteSpace(fromData) ? fromData : MessageText(dict);
        }

        private string MessageText(IDictionary<string, object> dict)
        {
            object value;
            if (!dict.TryGetValue("message", out value) || value == null) return null;
            string s;
            if (value is string)
            {
                s = (string)value;
            }
            else if (value is IDictionary || value is IList)
            {
                s = _serializer.Serialize(value);
            }
            else
            {
                s = Convert.ToString(value, CultureInfo.InvariantCulture);
            }
            return Truncate(s, MAX_MESSAGE_LENGTH);
        }

        private static string Truncate(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return value;
            return value.Length > maxLength ? value.Substring(0, maxLength) : value;
        }

        /// <summary>Che giữa số điện thoại khi ghi log (quy định không log thông tin bệnh nhân).</summary>
        private static string MaskPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone)) return "";
            string p = phone.Trim();
            if (p.Length <= 7) return new string('*', p.Length);
            return p.Substring(0, 4) + new string('*', p.Length - 7) + p.Substring(p.Length - 3);
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            if (_client != null) _client.Dispose();
        }
    }

    /// <summary>
    /// Zenify ZNS connection options. ApiKey + ApiSecret + OaId are required.
    /// BaseUrl defaults to DEFAULT_BASE_URL, SendPath defaults to DEFAULT_SEND_PATH.
    /// </summary>
    public class ZenifyZnsOptions
    {
        public const string DEFAULT_BASE_URL = "https://api-msghub.zenify.vn";
        public const string DEFAULT_SEND_PATH = "v1/zalo/send-zns";

        public string ApiKey { get; set; }
        public string ApiSecret { get; set; }

        /// <summary>Zalo OA Id gửi tin (trường "from", gửi dạng chuỗi).</summary>
        public string OaId { get; set; }

        public string BaseUrl { get; set; }

        /// <summary>Đường dẫn gửi tin, tương đối với BaseUrl. Để Zenify đổi phiên bản API thì chỉ sửa cấu hình.</summary>
        public string SendPath { get; set; }

        /// <summary>Định dạng số gửi đi: "84" (mặc định, 84xxxxxxxxx), "0" (0xxxxxxxxx), "+84" (+84xxxxxxxxx).</summary>
        public string PhoneFormat { get; set; }

        public int TimeoutSeconds { get; set; }

        /// <summary>1 = gửi kèm dlr=1 (nhận báo cáo giao tin); khác 1 = không gửi trường dlr.</summary>
        public int Dlr { get; set; }

        /// <summary>Danh sách mẫu tin khai trong cấu hình (xem ZenifyTemplateConfig).</summary>
        public IList<ZaloTemplate> Templates { get; set; }

        /// <summary>Lý do không đọc được cấu hình danh sách mẫu (VD JSON sai), để báo lên popup chọn mẫu. Null = không lỗi.</summary>
        public string TemplatesConfigError { get; set; }

        public ZenifyZnsOptions()
        {
            BaseUrl = DEFAULT_BASE_URL;
            SendPath = DEFAULT_SEND_PATH;
            PhoneFormat = "84";
            TimeoutSeconds = 30;
            Dlr = 0;
            Templates = new List<ZaloTemplate>();
        }
    }

    /// <summary>
    /// Dựng danh sách mẫu tin Zenify từ cấu hình (Zenify không có API liệt kê mẫu).
    /// Ánh xạ JSON -> ZaloTemplate giữ đúng cách GetZaloTemplatesProcessor đang đổ dữ liệu cho FE:
    ///   id -> TemplateCode (+ TemplateId nếu là số), name -> Content (tên mẫu), content -> Param (nội dung xem trước), quality -> Quality.
    /// </summary>
    public static class ZenifyTemplateConfig
    {
        /// <param name="templatesJson">Mảng JSON: [{"id":"...","name":"...","content":"...","quality":"..."}]. id bắt buộc, còn lại không bắt buộc.</param>
        /// <param name="fallbackTemplateIds">Các cặp LOGICAL=mã (MOS.SMS.ZALO_TEMPLATE_IDS): mỗi mã chưa có trong JSON thành 1 mẫu "LOGICAL (#mã)", không có nội dung xem trước.</param>
        public static List<ZaloTemplate> Build(string templatesJson, IDictionary<string, string> fallbackTemplateIds, IZaloLogger logger)
        {
            string configError;
            return Build(templatesJson, fallbackTemplateIds, logger, out configError);
        }

        /// <param name="configError">Lý do không đọc được templatesJson (sai JSON, không phải mảng); null nếu đọc được hoặc để trống.</param>
        public static List<ZaloTemplate> Build(string templatesJson, IDictionary<string, string> fallbackTemplateIds, IZaloLogger logger, out string configError)
        {
            List<ZaloTemplate> result = new List<ZaloTemplate>();
            HashSet<string> codes = new HashSet<string>(StringComparer.Ordinal);

            // JSON được ưu tiên: bỏ trùng theo mã.
            foreach (ZaloTemplate t in ParseJson(templatesJson, logger, out configError))
            {
                if (codes.Add(t.TemplateCode)) result.Add(t);
            }

            if (fallbackTemplateIds != null)
            {
                foreach (KeyValuePair<string, string> kv in fallbackTemplateIds)
                {
                    string code = kv.Value == null ? null : kv.Value.Trim();
                    if (string.IsNullOrEmpty(code) || !codes.Add(code)) continue;
                    result.Add(NewTemplate(code, kv.Key + " (#" + code + ")", null, null));
                }
            }
            return result;
        }

        private const string INVALID_JSON_MESSAGE = "MOS.SMS.ZENIFY_TEMPLATES sai định dạng JSON (cần mảng dạng [{\"id\":\"...\",\"name\":\"...\"}]), kiểm tra lại cấu hình";

        private static List<ZaloTemplate> ParseJson(string templatesJson, IZaloLogger logger, out string configError)
        {
            configError = null;
            List<ZaloTemplate> result = new List<ZaloTemplate>();
            if (string.IsNullOrWhiteSpace(templatesJson)) return result;

            object parsed;
            try
            {
                parsed = new JavaScriptSerializer().DeserializeObject(templatesJson);
            }
            catch (Exception ex)
            {
                if (logger != null) logger.LogError("Zenify templates config is not valid JSON: " + ex.Message, null);
                configError = INVALID_JSON_MESSAGE;
                return result;
            }

            IList items = parsed as IList;
            if (items == null)
            {
                if (logger != null) logger.LogWarning("Zenify templates config must be a JSON array");
                configError = INVALID_JSON_MESSAGE;
                return result;
            }

            foreach (object item in items)
            {
                IDictionary<string, object> raw = item as IDictionary<string, object>;
                if (raw == null) continue;
                Dictionary<string, object> dict = new Dictionary<string, object>(raw, StringComparer.OrdinalIgnoreCase);
                string code = GetString(dict, "id");
                if (string.IsNullOrEmpty(code)) continue;
                string name = GetString(dict, "name");
                result.Add(NewTemplate(code, string.IsNullOrEmpty(name) ? code : name, GetString(dict, "content"), GetString(dict, "quality")));
            }
            return result;
        }

        private static ZaloTemplate NewTemplate(string code, string name, string content, string quality)
        {
            ZaloTemplate t = new ZaloTemplate();
            t.TemplateCode = code;
            int numericId;
            if (int.TryParse(code, NumberStyles.Integer, CultureInfo.InvariantCulture, out numericId)) t.TemplateId = numericId;
            t.Content = name;
            t.Param = content;
            t.Quality = quality;
            return t;
        }

        private static string GetString(IDictionary<string, object> dict, string key)
        {
            object value;
            if (!dict.TryGetValue(key, out value) || value == null) return null;
            string s = value as string ?? Convert.ToString(value, CultureInfo.InvariantCulture);
            return string.IsNullOrWhiteSpace(s) ? null : s.Trim();
        }
    }
}
