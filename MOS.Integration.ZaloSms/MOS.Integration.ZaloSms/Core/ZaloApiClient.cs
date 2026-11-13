using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace MOS.Integration.ZaloSms
{
    public interface IZaloApiClient : IDisposable
    {
        Task<IDictionary<string, object>> SendSmsAsync(IDictionary<string, object> payload);
        Task<IDictionary<string, object>> ReceiveMessageStatusAsync(IDictionary<string, object> payload);
        Task<IDictionary<string, object>> GetTemplatesByOaAsync(IDictionary<string, object> payload);
    }

    /// <summary>
    /// Low level HTTP client that calls OneSMS Zalo API endpoints.
    /// </summary>
    public class ZaloApiClient : IZaloApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly JavaScriptSerializer _serializer;
        private readonly IZaloLogger _logger;
        private bool _disposed;

        public ZaloApiClient(ZaloSmsOptions options, IZaloLogger logger)
        {
            if (options == null)
            {
                throw new ArgumentNullException("options");
            }

            if (string.IsNullOrEmpty(options.BaseUrl))
            {
                throw new ZaloConfigException("ZaloSmsOptions.BaseUrl is required");
            }

            _logger = logger ?? new ZaloLogger();

            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri(options.BaseUrl);

            int timeoutSeconds = options.TimeoutSeconds > 0 ? options.TimeoutSeconds : 30;
            _httpClient.Timeout = TimeSpan.FromSeconds(timeoutSeconds);

            _serializer = new JavaScriptSerializer();
        }

        public Task<IDictionary<string, object>> SendSmsAsync(IDictionary<string, object> payload)
        {
            return PostJsonAsync("SendSMSZalo", payload);
        }

        public Task<IDictionary<string, object>> ReceiveMessageStatusAsync(IDictionary<string, object> payload)
        {
            return PostJsonAsync("ReceiveMessageZalo", payload);
        }

        public Task<IDictionary<string, object>> GetTemplatesByOaAsync(IDictionary<string, object> payload)
        {
            return PostJsonAsync("GetTemplateZaloByOa", payload);
        }

        private async Task<IDictionary<string, object>> PostJsonAsync(string relativeUrl, IDictionary<string, object> payload)
        {
            if (payload == null)
            {
                throw new ArgumentNullException("payload");
            }

            string json = _serializer.Serialize(payload);
            HttpContent content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = null;
            string responseContent = null;

            try
            {
                response = await _httpClient.PostAsync(relativeUrl, content).ConfigureAwait(false);
                responseContent = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                _logger.LogError("HTTP error when calling " + relativeUrl + ": " + ex.Message, ex);
                throw new ZaloSmsException("HTTP error when calling Zalo API", ex);
            }

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("Zalo API returned HTTP status " + response.StatusCode + " for " + relativeUrl, null);
            }

            try
            {
                object deserialized = _serializer.DeserializeObject(responseContent);
                IDictionary<string, object> dict = deserialized as IDictionary<string, object>;
                if (dict == null)
                {
                    throw new ZaloSmsException("Unexpected JSON response format from Zalo API");
                }

                return dict;
            }
            catch (Exception ex)
            {
                _logger.LogError("Failed to parse JSON response from Zalo API: " + ex.Message, ex);
                throw new ZaloSmsException("Failed to parse JSON response from Zalo API", ex);
            }
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _httpClient.Dispose();
        }
    }

    /// <summary>
    /// Configuration options used by ZaloSmsService and ZaloApiClient.
    /// Caller is responsible for reading values from configuration files.
    /// </summary>
    public class ZaloSmsOptions
    {
        public string BaseUrl { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string BrandName { get; set; }
        public string BrandNameSms { get; set; }
        public bool EnableResendSms { get; set; }
        public int TimeoutSeconds { get; set; }

        public ZaloSmsOptions()
        {
            BaseUrl = "https://zaloapi.conek.vn";
            EnableResendSms = false;
            TimeoutSeconds = 30;
        }
    }
}
