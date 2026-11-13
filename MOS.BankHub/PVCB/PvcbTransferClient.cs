using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MOS.BankHub.PVCB
{
    // =====================================================================
    //  CHUYỂN TIỀN (POST /transfer/deposit) - Chi hộ trong nước PVcomBank
    //  access_token được TRUYỀN VÀO, không phụ thuộc PvcbTokenManager.
    //
    //  NuGet cần có: Newtonsoft.Json, Portable.BouncyCastle (hoặc BouncyCastle)
    // =====================================================================

    /// <summary>
    /// Client gọi API chuyển tiền. Tự ký JWS-Signature cho request body,
    /// (tùy chọn) verify JWS-Signature của response body.
    /// Khuyến nghị: dùng 1 instance dùng chung (HttpClient bên trong là static).
    /// </summary>
    public sealed class PvcbTransferClient
    {
        private static readonly HttpClient _http;

        static PvcbTransferClient()
        {
            // .NET Framework 4.5 mặc định TLS 1.0 -> bật TLS 1.2 cho apis-uat.pvcombank.io
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            _http = new HttpClient { Timeout = TimeSpan.FromSeconds(60) };
        }

        private readonly string _depositUrl;
        private readonly string _clientId;
        private readonly string _privateKeyPem;   // private key của đối tác, để ký request
        private readonly string _publicKeyPem;     // public key PVCB, để verify response (có thể null)
        private readonly bool _verifyResponse;

        /// <param name="baseUrl">
        /// VD UAT: https://apis-uat.pvcombank.io/external-public/external-public/pay-on-behalf/v2.0.0
        /// </param>
        /// <param name="clientId">client-id PVCB cung cấp (header client-id)</param>
        /// <param name="partnerPrivateKeyPem">Private key (PEM, PKCS#8 hoặc PKCS#1) để ký JWS request</param>
        /// <param name="pvcbPublicKeyPem">Public key PVCB (PEM) để verify JWS response. Null = bỏ verify.</param>
        public PvcbTransferClient(
            string baseUrl,
            string clientId,
            string partnerPrivateKeyPem,
            string pvcbPublicKeyPem = null)
        {
            if (string.IsNullOrWhiteSpace(baseUrl)) throw new ArgumentNullException("baseUrl");
            if (string.IsNullOrWhiteSpace(clientId)) throw new ArgumentNullException("clientId");
            if (string.IsNullOrWhiteSpace(partnerPrivateKeyPem)) throw new ArgumentNullException("partnerPrivateKeyPem");

            _depositUrl = baseUrl.TrimEnd('/') + "/transfer/deposit";
            _clientId = clientId;
            _privateKeyPem = partnerPrivateKeyPem;
            _publicKeyPem = pvcbPublicKeyPem;
            _verifyResponse = !string.IsNullOrWhiteSpace(pvcbPublicKeyPem);
        }

        /// <summary>
        /// Gọi API chuyển tiền. Trả về DepositResult (IsSuccess = code "00").
        /// </summary>
        /// <param name="req">Thông tin lệnh chuyển</param>
        /// <param name="accessToken">access_token (chuỗi token, KHÔNG kèm tiền tố "Bearer")</param>
        public async Task<DepositResult> DepositAsync(
            DepositRequest req,
            string accessToken,
            CancellationToken ct = default(CancellationToken))
        {
            if (req == null) throw new ArgumentNullException("req");
            if (string.IsNullOrWhiteSpace(accessToken)) throw new ArgumentNullException("accessToken");
            Validate(req);

            // Body PHẢI được ký và gửi đi đúng y nguyên (ký chuỗi nào thì gửi chuỗi đó).
            string body = BuildRequestBody(req);
            Inventec.Common.Logging.LogSystem.Info("Transfer body: " + body);
            string jwsSignature = PvcbJwsSigner.SignDetached(body, _privateKeyPem);
            string requestId = Guid.NewGuid().ToString();

            using (var httpReq = new HttpRequestMessage(HttpMethod.Post, _depositUrl))
            {
                httpReq.Content = new StringContent(body, Encoding.UTF8, "application/json");
                httpReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                httpReq.Headers.TryAddWithoutValidation("Request-ID", requestId);
                httpReq.Headers.TryAddWithoutValidation("client-id", _clientId);
                httpReq.Headers.TryAddWithoutValidation("JWS-Signature", jwsSignature);

                using (var httpResp = await _http.SendAsync(httpReq, ct).ConfigureAwait(false))
                {
                    string respBody = await httpResp.Content.ReadAsStringAsync().ConfigureAwait(false);
                    Inventec.Common.Logging.LogSystem.Info("Transfer respBody: " + respBody);

                    // Response lỗi (4xx/5xx) có thể do gateway sinh ra, không kèm JWS-Signature
                    // -> không verify, trả kết quả lỗi để không che mất HTTP status thật.
                    if (!httpResp.IsSuccessStatusCode)
                    {
                        Inventec.Common.Logging.LogSystem.Warn("Transfer HTTP " + (int)httpResp.StatusCode + ". Url: " + _depositUrl + ", Request-ID: " + requestId);
                        return ParseResult(requestId, (int)httpResp.StatusCode, respBody);
                    }

                    // (Tùy chọn) Verify chữ ký JWS của response để đảm bảo toàn vẹn dữ liệu.
                    if (_verifyResponse)
                    {
                        string respSig = GetHeader(httpResp, "JWS-Signature");
                        if (string.IsNullOrEmpty(respSig) ||
                            !PvcbJwsSigner.VerifyDetached(respBody, respSig, _publicKeyPem))
                        {
                            throw new PvcbTransferException(
                                requestId, (int)httpResp.StatusCode, null,
                                "Chữ ký JWS của response không hợp lệ.", respBody);
                        }
                    }

                    return ParseResult(requestId, (int)httpResp.StatusCode, respBody);
                }
            }
        }

        /// <summary>Định dạng DateTime UTC theo yêu cầu: yyyy-MM-ddTHH:mm:ssZ</summary>
        public static string FormatDateTime(DateTime dt)
        {
            return dt.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ");
        }

        // ===================== Internal =====================

        private static void Validate(DepositRequest r)
        {
            if (string.IsNullOrEmpty(r.TransId)) throw new ArgumentException("TransId không được rỗng.");
            if (r.TransId.Length > 12) throw new ArgumentException("TransId tối đa 12 ký tự.");
            if (string.IsNullOrEmpty(r.DateTime)) throw new ArgumentException("DateTime không được rỗng.");
            if (string.IsNullOrEmpty(r.SourceNumber)) throw new ArgumentException("SourceNumber không được rỗng.");
            if (r.SourceType != "ACC" && r.SourceType != "PAN")
                throw new ArgumentException("SourceType phải là 'ACC' hoặc 'PAN'.");
            if (string.IsNullOrEmpty(r.SourceName)) throw new ArgumentException("SourceName không được rỗng.");
            if (r.Amount <= 0) throw new ArgumentException("Amount phải > 0.");
            // transRefNum lấy từ response API truy vấn (inquiry). Với chuyển nội bộ PVCB (ITFT)
            // inquiry trả transRefNum rỗng nên KHÔNG bắt buộc.
            if (string.IsNullOrEmpty(r.TransDesc)) throw new ArgumentException("TransDesc không được rỗng.");
            if (r.TransDesc.Length > 210) throw new ArgumentException("TransDesc tối đa 210 ký tự.");

            bool hasBinId = !string.IsNullOrEmpty(r.BinId);
            bool hasBinCode = !string.IsNullOrEmpty(r.BinCode);
            if (hasBinId == hasBinCode)
                throw new ArgumentException("Phải truyền đúng MỘT trong hai: BinId hoặc BinCode.");
        }

        private static string BuildRequestBody(DepositRequest r)
        {
            var dto = new
            {
                data = new
                {
                    transId = r.TransId,
                    dateTime = r.DateTime,
                    creditorAccount = new
                    {
                        sourceNumber = r.SourceNumber,
                        sourceType = r.SourceType,
                        sourceName = r.SourceName
                    },
                    instructedAmount = new { amount = r.Amount },
                    transRefNum = r.TransRefNum
                },
                risk = new
                {
                    transDesc = r.TransDesc,
                    // TODO vá tạm: MOS.MANAGER bản đang chạy truyền mã BIN 6 số (VD 970418) vào BinId,
                    // theo TLTH PVCB mã này phải đi vào risk.binCode -> gửi chéo sang binCode.
                    // Gỡ khi MOS.MANAGER đã truyền BinCode đúng.
                    binId = (string)null,
                    binCode = !string.IsNullOrEmpty(r.BinCode) ? r.BinCode : r.BinId
                }
            };

            var settings = new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore };
            return JsonConvert.SerializeObject(dto, settings);
        }

        private static DepositResult ParseResult(string requestId, int httpStatus, string body)
        {
            var result = new DepositResult
            {
                RequestId = requestId,
                HttpStatus = httpStatus,
                RawBody = body
            };

            try
            {
                var j = JObject.Parse(body);
                result.Code = (string)j["code"];
                result.Message = (string)j["message"];
                // Một số lỗi nghiệp vụ (VD code 027 từ T24) trả mô tả ở "detail"/"title" thay vì "message"
                if (string.IsNullOrWhiteSpace(result.Message)) result.Message = GetStr(j, "detail");
                if (string.IsNullOrWhiteSpace(result.Message)) result.Message = GetStr(j, "title");
                result.Type = (string)j["type"];

                // Lỗi do gateway sinh: {"httpCode","httpMessage","moreInformation"}
                if (result.Code == null && j["httpCode"] != null)
                {
                    result.Code = (string)j["httpCode"];
                    result.Message = (string)j["httpMessage"] + " - " + (string)j["moreInformation"];
                }

                var meta = j["meta"];
                if (meta != null && meta.Type == JTokenType.Object)
                {
                    result.RefNum = (string)meta["refNum"];
                    result.FtId = (string)meta["ftId"];
                    result.SystemTrace = (string)meta["systemTrace"];
                }

                var data = j["data"];
                if (data != null && data.Type == JTokenType.Object)
                    result.TransRefNum = (string)data["transRefNum"];
            }
            catch
            {
                // Giữ RawBody để debug nếu body không phải JSON hợp lệ.
            }

            result.IsSuccess = httpStatus >= 200 && httpStatus < 300 && result.Code == "00";
            return result;
        }

        private static string GetStr(JObject j, string name)
        {
            var v = j[name] as JValue;
            return v != null && v.Value != null ? v.Value.ToString() : null;
        }

        private static string GetHeader(HttpResponseMessage resp, string name)
        {
            IEnumerable<string> values;
            if (resp.Headers.TryGetValues(name, out values))
                foreach (var v in values) return v;
            return null;
        }
    }

    

    // ===================== Models & Exception =====================

    public sealed class DepositRequest
    {
        /// <summary>Mã giao dịch (String, tối đa 12).</summary>
        public string TransId { get; set; }

        /// <summary>Thời gian giao dịch, định dạng yyyy-MM-ddTHH:mm:ssZ (dùng FormatDateTime).</summary>
        public string DateTime { get; set; }

        /// <summary>Số tài khoản/thẻ thụ hưởng.</summary>
        public string SourceNumber { get; set; }

        /// <summary>Loại: ACC (tài khoản) hoặc PAN (thẻ).</summary>
        public string SourceType { get; set; }// = "ACC";

        /// <summary>Tên chủ tài khoản/thẻ thụ hưởng.</summary>
        public string SourceName { get; set; }

        /// <summary>Số tiền cần chuyển.</summary>
        public long Amount { get; set; }

        /// <summary>Số tham chiếu Napas - lấy từ response API truy vấn (inquiry) trước đó.</summary>
        public string TransRefNum { get; set; }

        /// <summary>Nội dung chuyển khoản: tiếng Việt KHÔNG dấu, KHÔNG ký tự đặc biệt, tối đa 210.</summary>
        public string TransDesc { get; set; }

        /// <summary>Mã ID ngân hàng nhận (lấy từ API danh sách NH). Dùng MỘT trong BinId/BinCode.</summary>
        public string BinId { get; set; }

        /// <summary>Mã Code ngân hàng nhận (lấy từ API danh sách NH). Dùng MỘT trong BinId/BinCode.</summary>
        public string BinCode { get; set; }
    }

    public sealed class DepositResult
    {
        public bool IsSuccess { get; set; }
        public string Code { get; set; }          // "00" = thành công
        public string Message { get; set; }
        public string Type { get; set; }          // validate / ESB_ERROR ...
        public int HttpStatus { get; set; }
        public string RequestId { get; set; }

        // meta (khi thành công)
        public string RefNum { get; set; }         // số tham chiếu ESB
        public string FtId { get; set; }           // số bút toán trong core PVCB
        public string SystemTrace { get; set; }    // số trace Napas
        public string TransRefNum { get; set; }    // số tham chiếu Napas

        public string RawBody { get; set; }
    }

    public sealed class PvcbTransferException : Exception
    {
        public string RequestId { get; private set; }
        public int HttpStatus { get; private set; }
        public string Code { get; private set; }
        public string RawBody { get; private set; }

        public PvcbTransferException(string requestId, int httpStatus, string code, string message, string rawBody)
            : base(message)
        {
            RequestId = requestId;
            HttpStatus = httpStatus;
            Code = code;
            RawBody = rawBody;
        }
    }
}
