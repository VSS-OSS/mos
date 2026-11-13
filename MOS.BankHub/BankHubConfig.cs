using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.BankHub
{
    public class BankHubConfig
    {
        // API paths
        private const string PATH_GET_BEN_NAME = "/bank-hub/money-transfer/v1.0/get-ben-name";
        private const string PATH_MAKE_TRANSFER = "/bank-hub/money-transfer/v1.0/make-transfer";
        private const string PATH_QUERY_RESULT = "/bank-hub/money-transfer/v1.0/query-result-transfer";

        /// <summary>
        /// Base URL của API (không bao gồm path).
        /// Mặc định: Sandbox, không mã hóa (Server to Server).
        /// </summary>
        public string BaseUrl { get; set; }

        /// <summary>
        /// Access token dùng để xác thực (Bearer token).
        /// Lấy từ API OAuth xác thực của MB.
        /// </summary>
        public string AccessToken { get; set; }

        /// <summary>Timeout cho mỗi HTTP request (giây). Mặc định: 30s</summary>
        public int TimeoutSeconds { get; set; }

        /// <summary>Có dùng proxy không</summary>
        public bool UseProxy { get; set; }

        /// <summary>Địa chỉ proxy (nếu UseProxy = true)</summary>
        public string ProxyUrl { get; set; }

        /// <summary>
        /// Tạo cấu hình cho môi trường Production - Server to Server (không mã hóa)
        /// </summary>
        public static BankHubConfig Production(string  baseUrl, string accessToken)
        {
            return new BankHubConfig
            {
                BaseUrl = baseUrl,
                AccessToken = accessToken,
                TimeoutSeconds = 30
            };
        }

        /// <summary>
        /// Tạo cấu hình tùy chỉnh
        /// </summary>
        public static BankHubConfig Custom(string baseUrl, string accessToken, int timeoutSeconds = 30)
        {
            return new BankHubConfig
            {
                BaseUrl = baseUrl.TrimEnd('/'),
                AccessToken = accessToken,
                TimeoutSeconds = timeoutSeconds
            };
        }

        /// <summary>Lấy URL đầy đủ cho API lấy tên người thụ hưởng</summary>
        public string GetBenNameUrl() { return BaseUrl + PATH_GET_BEN_NAME; }

        /// <summary>Lấy URL đầy đủ cho API tạo giao dịch chuyển tiền</summary>
        public string MakeTransferUrl() { return BaseUrl + PATH_MAKE_TRANSFER; }

        /// <summary>Lấy URL đầy đủ cho API truy vấn kết quả giao dịch</summary>
        public string QueryResultUrl() { return BaseUrl + PATH_QUERY_RESULT; }
    }
}
