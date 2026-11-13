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
{// =====================================================================
    //  TRUY VẤN THÔNG TIN TÀI KHOẢN THỤ HƯỞNG (POST /transfer/inquiry)
    //  Chi hộ trong nước PVcomBank.
    //
    //  - access_token TRUYỀN VÀO, không phụ thuộc PvcbTokenManager.
    //  - Tái sử dụng PvcbJwsSigner (định nghĩa trong PvcbTransferClient.cs).
    //
    //  Mục đích: gọi inquiry để LẤY sourceName (đối chiếu tên người nhận)
    //  và transRefNum -> dùng cho API chuyển tiền (deposit) sau đó.
    //
    //  NuGet cần có: Newtonsoft.Json, Portable.BouncyCastle (cho PvcbJwsSigner)
    // =====================================================================

    public sealed class PvcbInquiryClient
    {
        private static readonly HttpClient _http;

        static PvcbInquiryClient()
        {
            // .NET Framework 4.5 mặc định TLS 1.0 -> bật TLS 1.2 cho apis-uat.pvcombank.io
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            _http = new HttpClient { Timeout = TimeSpan.FromSeconds(60) };
        }

        private readonly string _inquiryUrl;
        private readonly string _clientId;
        private readonly string _privateKeyPem;
        private readonly string _publicKeyPem;
        private readonly bool _verifyResponse;

        /// <param name="baseUrl">
        /// VD UAT: https://apis-uat.pvcombank.io/external-public/external-public/pay-on-behalf/v2.0.0
        /// </param>
        /// <param name="clientId">client-id PVCB cung cấp (header client-id)</param>
        /// <param name="partnerPrivateKeyPem">Private key (PEM) để ký JWS request</param>
        /// <param name="pvcbPublicKeyPem">Public key PVCB (PEM) để verify JWS response. Null = bỏ verify.</param>
        public PvcbInquiryClient(
            string baseUrl,
            string clientId,
            string partnerPrivateKeyPem,
            string pvcbPublicKeyPem = null)
        {
            if (string.IsNullOrWhiteSpace(baseUrl)) throw new ArgumentNullException("baseUrl");
            if (string.IsNullOrWhiteSpace(clientId)) throw new ArgumentNullException("clientId");
            if (string.IsNullOrWhiteSpace(partnerPrivateKeyPem)) throw new ArgumentNullException("partnerPrivateKeyPem");

            _inquiryUrl = baseUrl.TrimEnd('/') + "/transfer/inquiry";
            _clientId = clientId;
            _privateKeyPem = partnerPrivateKeyPem;
            _publicKeyPem = pvcbPublicKeyPem;
            _verifyResponse = !string.IsNullOrWhiteSpace(pvcbPublicKeyPem);
        }

        /// <summary>
        /// Gọi API truy vấn thông tin tài khoản thụ hưởng.
        /// Khi thành công (code "00"): InquiryResult.SourceName và .TransRefNum đã sẵn sàng cho bước chuyển tiền.
        /// </summary>
        /// <param name="req">Thông tin truy vấn</param>
        /// <param name="accessToken">access_token (chuỗi token, KHÔNG kèm tiền tố "Bearer")</param>
        public async Task<InquiryResult> InquiryAsync(
            InquiryRequest req,
            string accessToken,
            CancellationToken ct = default(CancellationToken))
        {
            if (req == null) throw new ArgumentNullException("req");
            if (string.IsNullOrWhiteSpace(accessToken)) throw new ArgumentNullException("accessToken");
            Validate(req);

            // Ký đúng chuỗi gửi đi (ký chuỗi nào thì gửi chuỗi đó).
            string body = BuildRequestBody(req);
            Inventec.Common.Logging.LogSystem.Info("Inquiry body: " + body);
            string jwsSignature = PvcbJwsSigner.SignDetached(body, _privateKeyPem);
            string requestId = Guid.NewGuid().ToString();

            using (var httpReq = new HttpRequestMessage(HttpMethod.Post, _inquiryUrl))
            {
                httpReq.Content = new StringContent(body, Encoding.UTF8, "application/json");
                httpReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                httpReq.Headers.TryAddWithoutValidation("Request-ID", requestId);
                httpReq.Headers.TryAddWithoutValidation("client-id", _clientId);
                httpReq.Headers.TryAddWithoutValidation("JWS-Signature", jwsSignature);

                using (var httpResp = await _http.SendAsync(httpReq, ct).ConfigureAwait(false))
                {
                    string respBody = await httpResp.Content.ReadAsStringAsync().ConfigureAwait(false);
                    Inventec.Common.Logging.LogSystem.Info("Inquiry respBody: " + respBody);

                    // Response lỗi (4xx/5xx) có thể do gateway sinh ra, không kèm JWS-Signature
                    // -> không verify, trả kết quả lỗi để không che mất HTTP status thật.
                    if (!httpResp.IsSuccessStatusCode)
                    {
                        Inventec.Common.Logging.LogSystem.Warn("Inquiry HTTP " + (int)httpResp.StatusCode + ". Url: " + _inquiryUrl + ", Request-ID: " + requestId);
                        return ParseResult(requestId, (int)httpResp.StatusCode, respBody);
                    }

                    if (_verifyResponse)
                    {
                        string respSig = GetHeader(httpResp, "JWS-Signature");
                        if (string.IsNullOrEmpty(respSig) ||
                            !PvcbJwsSigner.VerifyDetached(respBody, respSig, _publicKeyPem))
                        {
                            throw new PvcbInquiryException(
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

        private static void Validate(InquiryRequest r)
        {
            if (string.IsNullOrEmpty(r.TransId)) throw new ArgumentException("TransId không được rỗng.");
            if (string.IsNullOrEmpty(r.DateTime)) throw new ArgumentException("DateTime không được rỗng.");
            if (string.IsNullOrEmpty(r.SourceNumber)) throw new ArgumentException("SourceNumber không được rỗng.");
            if (r.SourceType != "ACC" && r.SourceType != "PAN")
                throw new ArgumentException("SourceType phải là 'ACC' hoặc 'PAN'.");

            bool hasBinId = !string.IsNullOrEmpty(r.BinId);
            bool hasBinCode = !string.IsNullOrEmpty(r.BinCode);
            if (hasBinId == hasBinCode)
                throw new ArgumentException("Phải truyền đúng MỘT trong hai: BinId hoặc BinCode.");
        }

        private static string BuildRequestBody(InquiryRequest r)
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
                        sourceType = r.SourceType
                    }
                },
                risk = new
                {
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

        private static InquiryResult ParseResult(string requestId, int httpStatus, string body)
        {
            var result = new InquiryResult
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

                var data = j["data"];
                if (data != null && data.Type == JTokenType.Object)
                {
                    result.TransRefNum = (string)data["transRefNum"];

                    var ca = data["creditorAccount"];
                    if (ca != null && ca.Type == JTokenType.Object)
                    {
                        result.SourceNumber = (string)ca["sourceNumber"];
                        result.SourceType = (string)ca["sourceType"];
                        result.SourceName = (string)ca["sourceName"];
                    }
                }

                var meta = j["meta"];
                if (meta != null && meta.Type == JTokenType.Object)
                {
                    result.AuId = (string)meta["auId"];
                    result.RefNum = (string)meta["refNum"];
                    result.SystemTrace = (string)meta["systemTrace"];
                }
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

    public sealed class InquiryRequest
    {
        /// <summary>Mã giao dịch (String, theo spec tối đa 12).</summary>
        public string TransId { get; set; }

        /// <summary>Thời gian giao dịch, định dạng yyyy-MM-ddTHH:mm:ssZ (dùng FormatDateTime).</summary>
        public string DateTime { get; set; }

        /// <summary>Số tài khoản/thẻ thụ hưởng cần truy vấn.</summary>
        public string SourceNumber { get; set; }

        /// <summary>Loại: ACC (tài khoản) hoặc PAN (thẻ).</summary>
        public string SourceType { get; set; }// = "ACC";

        /// <summary>Mã ID ngân hàng nhận (lấy từ API danh sách NH). Dùng MỘT trong BinId/BinCode.</summary>
        public string BinId { get; set; }

        /// <summary>Mã Code ngân hàng nhận (lấy từ API danh sách NH). Dùng MỘT trong BinId/BinCode.</summary>
        public string BinCode { get; set; }
    }

    public sealed class InquiryResult
    {
        public bool IsSuccess { get; set; }
        public string Code { get; set; }          // "00" = thành công
        public string Message { get; set; }
        public string Type { get; set; }          // validate / ESB_ERROR ...
        public int HttpStatus { get; set; }
        public string RequestId { get; set; }

        // data.creditorAccount
        public string SourceNumber { get; set; }
        public string SourceType { get; set; }
        public string SourceName { get; set; }     // <-- tên người thụ hưởng, dùng để đối chiếu
        public string TransRefNum { get; set; }     // <-- truyền vào API chuyển tiền (deposit)

        // meta
        public string AuId { get; set; }
        public string RefNum { get; set; }
        public string SystemTrace { get; set; }

        public string RawBody { get; set; }
    }

    public sealed class PvcbInquiryException : Exception
    {
        public string RequestId { get; private set; }
        public int HttpStatus { get; private set; }
        public string Code { get; private set; }
        public string RawBody { get; private set; }

        public PvcbInquiryException(string requestId, int httpStatus, string code, string message, string rawBody)
            : base(message)
        {
            RequestId = requestId;
            HttpStatus = httpStatus;
            Code = code;
            RawBody = rawBody;
        }
    }
}
