using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace MOS.BankHub.Helpers
{
    /// <summary>
    /// Helper thực hiện HTTP request tới BankHub API.
    /// Tương thích .NET Framework 4.5 (dùng HttpWebRequest/WebClient).
    /// </summary>
    internal static class HttpHelper
    {
        /// <summary>
        /// Gửi HTTP POST request với JSON body, trả về response dạng string.
        /// </summary>
        /// <param name="url">URL đích</param>
        /// <param name="requestBody">Body JSON đã serialize</param>
        /// <param name="config">Cấu hình kết nối</param>
        /// <param name="transactionId">transactionId để check trùng giao dịch</param>
        /// <param name="clientMessageId">clientMessageId (optional)</param>
        /// <returns>Response body dạng string</returns>
        public static string PostJson(
            string url,
            string requestBody,
            BankHubConfig config,
            string transactionId,
            string clientMessageId = null)
        {
            // SSL/TLS - hỗ trợ TLS 1.2
            ServicePointManager.SecurityProtocol =
                SecurityProtocolType.Tls12 |
                SecurityProtocolType.Tls11 |
                SecurityProtocolType.Tls;

            var request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "POST";
            request.ContentType = "application/json";
            request.Accept = "application/json";
            request.Timeout = config.TimeoutSeconds * 1000;
            request.KeepAlive = true;

            // Headers
            request.Headers.Add("Authorization", "Bearer " + config.AccessToken);
            request.Headers.Add("transactionId", transactionId);

            if (!string.IsNullOrEmpty(clientMessageId))
            {
                request.Headers.Add("clientMessageId", clientMessageId);
            }

            // Proxy
            if (config.UseProxy && !string.IsNullOrEmpty(config.ProxyUrl))
            {
                request.Proxy = new WebProxy(config.ProxyUrl, false);
            }
            else
            {
                request.Proxy = WebRequest.DefaultWebProxy;
            }

            Inventec.Common.Logging.LogSystem.Info("requestBody: " + requestBody);
            Inventec.Common.Logging.LogSystem.Info("request URL: " + url);
            Inventec.Common.Logging.LogSystem.Info("transactionId: " + transactionId);
            Inventec.Common.Logging.LogSystem.Info("clientMessageId: " + (clientMessageId ?? "null"));

            // Write body
            byte[] bodyBytes = Encoding.UTF8.GetBytes(requestBody);
            request.ContentLength = bodyBytes.Length;

            using (var stream = request.GetRequestStream())
            {
                stream.Write(bodyBytes, 0, bodyBytes.Length);
            }

            // Read response
            try
            {
                using (var response = (HttpWebResponse)request.GetResponse())
                {
                    return ReadResponse(response);
                }
            }
            catch (WebException ex)
            {
                // Server trả về lỗi HTTP (4xx, 5xx) - vẫn đọc body để lấy thông tin lỗi
                if (ex.Response != null)
                {
                    return ReadResponse((HttpWebResponse)ex.Response);
                }
                throw new BankHubException("Lỗi kết nối tới BankHub API: " + ex.Message, ex);
            }
        }

        private static string ReadResponse(HttpWebResponse response)
        {
            using (var reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
            {
                return reader.ReadToEnd();
            }
        }
    }

    /// <summary>Exception đặc thù cho BankHub Client</summary>
    public class BankHubException : Exception
    {
        public BankHubException(string message) : base(message) { }
        public BankHubException(string message, Exception inner) : base(message, inner) { }
    }
}
