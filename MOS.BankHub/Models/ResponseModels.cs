using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.BankHub.Models
{
    // =============================================
    // FLEXIBLE DATA CONVERTER
    // =============================================

    /// <summary>
    /// Xử lý trường hợp bank trả "data" với kiểu không nhất quán:
    /// - Bình thường: data = { object }
    /// - Lỗi 401/5xx: data = "" hoặc data = null hoặc data = "some string"
    /// Converter sẽ trả về null thay vì throw exception.
    ///
    /// Dùng non-generic để tránh lỗi "attribute argument cannot use type parameters".
    /// Được đăng ký toàn cục trong JsonHelper thay vì dùng [JsonConverter] attribute.
    /// </summary>
    internal class FlexibleDataConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            // Chỉ áp dụng cho class (reference type), không áp dụng cho primitive/string
            return objectType.IsClass && objectType != typeof(string);
        }

        public override object ReadJson(JsonReader reader, Type objectType,
            object existingValue, JsonSerializer serializer)
        {
            var token = JToken.Load(reader);

            // data = null, "", hoặc bất kỳ primitive nào → trả null
            if (token.Type == JTokenType.Null
                || token.Type == JTokenType.String
                || token.Type == JTokenType.Integer
                || token.Type == JTokenType.Boolean)
            {
                return null;
            }

            // data = { object } hợp lệ → deserialize bình thường
            // Tạo serializer mới KHÔNG có converter này để tránh đệ quy vô tận
            if (token.Type == JTokenType.Object)
            {
                var innerSerializer = new JsonSerializer
                {
                    NullValueHandling = serializer.NullValueHandling,
                    MissingMemberHandling = serializer.MissingMemberHandling
                };
                return token.ToObject(objectType, innerSerializer);
            }

            // Trường hợp còn lại (array, ...) → trả null, không throw
            return null;
        }

        public override void WriteJson(JsonWriter writer, object value,
            JsonSerializer serializer)
        {
            serializer.Serialize(writer, value);
        }
    }

    // =============================================
    // COMMON MODELS
    // =============================================

    /// <summary>Kết quả chi tiết từ microservice</summary>
    public class ResultDto
    {
        /// <summary>Thông báo lỗi</summary>
        public string message { get; set; }

        /// <summary>Trạng thái: true = thành công, false = lỗi</summary>
        public bool ok { get; set; }

        /// <summary>Mã lỗi trả về của MS</summary>
        public string responseCode { get; set; }
    }

    /// <summary>Thông tin cut off time</summary>
    public class CutOffTimeDto
    {
        /// <summary>Có trong khoảng cut off time không</summary>
        public bool? nowOnCutOffTimeRange { get; set; }

        /// <summary>Thời gian làm việc [EVENT_START_TIME, EVENT_END_TIME] định dạng HH:mm:ss</summary>
        public List<string> workingTimeDto { get; set; }
    }

    // =============================================
    // BASE RESPONSE
    // =============================================

    /// <summary>Response chung cho tất cả API</summary>
    public class BaseApiResponse<T> where T : class
    {
        /// <summary>Trạng thái HTTP. != 2xx: có lỗi; 2xx: Thành công</summary>
        public int status { get; set; }

        /// <summary>Lỗi trả về (chuẩn SOA)</summary>
        public string error { get; set; }

        /// <summary>Mã lỗi SOA</summary>
        public string soaErrorCode { get; set; }

        /// <summary>Mô tả lỗi SOA</summary>
        public string soaErrorDesc { get; set; }

        /// <summary>
        /// Mã lỗi theo format lỗi phi chuẩn của bank (vd: "401").
        /// Một số response lỗi dùng errorCode thay vì status.
        /// </summary>
        public string errorCode { get; set; }

        /// <summary>
        /// Mô tả lỗi phi chuẩn (vd: ["Unauthorized"]).
        /// Một số response lỗi dùng errorDesc thay vì soaErrorDesc.
        /// </summary>
        public List<string> errorDesc { get; set; }

        /// <summary>Đường dẫn Http servlet request path</summary>
        public string path { get; set; }

        /// <summary>Id để check trùng giao dịch</summary>
        public string transactionId { get; set; }

        /// <summary>Id giao dịch được sinh ra từ client</summary>
        public string clientMessageId { get; set; }

        /// <summary>
        /// Dữ liệu trả về.
        /// Có thể là null khi bank trả response lỗi với data = "" hoặc data = null.
        /// FlexibleDataConverter (đăng ký trong JsonHelper) xử lý việc này tự động.
        /// </summary>
        public T data { get; set; }

        /// <summary>
        /// Kiểm tra response có thành công không.
        /// Xét cả status HTTP lẫn errorCode phi chuẩn của bank.
        /// </summary>
        public bool IsSuccess()
        {
            // errorCode phi chuẩn (vd lỗi 401) → không thành công
            if (!string.IsNullOrEmpty(errorCode) && errorCode != "200")
                return false;

            return status >= 200 && status < 300;
        }

        /// <summary>Lấy mô tả lỗi để log/hiển thị, ưu tiên errorDesc phi chuẩn nếu có</summary>
        public string GetErrorDescription()
        {
            if (errorDesc != null && errorDesc.Count > 0)
                return string.Join("; ", errorDesc);

            if (!string.IsNullOrEmpty(soaErrorDesc))
                return soaErrorDesc;

            return error ?? string.Empty;
        }
    }

    // =============================================
    // RESPONSE DATA MODELS
    // =============================================

    /// <summary>Data: Lấy tên người thụ hưởng</summary>
    public class GetBenNameData
    {
        /// <summary>Mã ngân hàng</summary>
        public string bankCode { get; set; }

        /// <summary>Số tài khoản</summary>
        public string accountNumber { get; set; }

        /// <summary>Loại thông tin cần truy vấn (ACCOUNT)</summary>
        public string accountType { get; set; }

        /// <summary>Tên tài khoản</summary>
        public string accountName { get; set; }

        /// <summary>Kết quả trả về chi tiết</summary>
        public ResultDto result { get; set; }
    }

    /// <summary>Data: Tạo giao dịch chuyển tiền đơn</summary>
    public class MakeTransferData
    {
        /// <summary>Mã công ty</summary>
        public string corpId { get; set; }

        /// <summary>ClientID định danh của đối tác partner</summary>
        public string clientId { get; set; }

        /// <summary>Tài khoản nguồn</summary>
        public string sourceAccount { get; set; }

        /// <summary>Số tiền chuyển</summary>
        public long amount { get; set; }

        /// <summary>Mã ngân hàng thụ hưởng</summary>
        public string benBankCode { get; set; }

        /// <summary>Tài khoản thụ hưởng (sau khi đã replace ký tự đặc biệt)</summary>
        public string benAccount { get; set; }

        /// <summary>Tên người thụ hưởng do đối tác truyền (sau khi đã replace)</summary>
        public string benName { get; set; }

        /// <summary>Loại tài khoản thụ hưởng (ACCOUNT)</summary>
        public string benAccountType { get; set; }

        /// <summary>Nội dung chuyển tiền (sau khi đã replace ký tự đặc biệt)</summary>
        public string description { get; set; }

        /// <summary>1: người chuyển chịu; 2: người nhận chịu</summary>
        public int? feeType { get; set; }

        /// <summary>Số tham chiếu giao dịch</summary>
        public string refNo { get; set; }

        /// <summary>Phí giao dịch (không VAT)</summary>
        public long? fee { get; set; }

        /// <summary>Phí VAT</summary>
        public long? vat { get; set; }

        /// <summary>Tên người thụ hưởng do hệ thống trả về</summary>
        public string benNameAfterCheck { get; set; }

        /// <summary>Kênh chuyển tiền: FAST | INHOUSE | IBPS</summary>
        public string transType { get; set; }

        /// <summary>Thông tin cut off time</summary>
        public CutOffTimeDto cutOffTimeDto { get; set; }

        /// <summary>Kết quả trả về chi tiết</summary>
        public ResultDto result { get; set; }
    }

    /// <summary>Data: Truy vấn kết quả giao dịch</summary>
    public class QueryTransferResultData
    {
        /// <summary>Số tham chiếu do Biz sinh ra</summary>
        public string refNo { get; set; }

        /// <summary>Số tiền chuyển</summary>
        public long amount { get; set; }

        /// <summary>Tài khoản thụ hưởng</summary>
        public string benAccount { get; set; }

        /// <summary>Loại tài khoản thụ hưởng: ACCOUNT | CARD</summary>
        public string benAccountType { get; set; }

        /// <summary>Mã ngân hàng thụ hưởng</summary>
        public string benBankCode { get; set; }

        /// <summary>Tên người thụ hưởng (sau khi đã replace)</summary>
        public string benName { get; set; }

        /// <summary>Nội dung chuyển tiền (sau khi đã replace)</summary>
        public string description { get; set; }

        /// <summary>Phí giao dịch (không VAT)</summary>
        public long? fee { get; set; }

        /// <summary>Loại phí: 1 = người chuyển chịu</summary>
        public int? feeType { get; set; }

        /// <summary>Tài khoản nguồn</summary>
        public string sourceAccount { get; set; }

        /// <summary>
        /// Trạng thái giao dịch:
        /// PENDING_APPROVAL | REJECTED | FAIL | SUCCESS | TIMEOUT | EXPIRED | UNKNOWN
        /// </summary>
        public string transactionStatus { get; set; }

        /// <summary>Kênh chuyển tiền: INHOUSE | NAPAS | IBPS</summary>
        public string transType { get; set; }

        /// <summary>Phí VAT</summary>
        public long? vat { get; set; }

        /// <summary>Tổng phí = Fee + VAT</summary>
        public long? totalFee { get; set; }

        /// <summary>Lý do từ chối duyệt</summary>
        public string reasonForRejection { get; set; }

        /// <summary>Mã giao dịch hạch toán trên T24</summary>
        public string @ref { get; set; }

        /// <summary>Ngày tạo, định dạng: dd/MM/yyyy hh:mm:ss</summary>
        public string createdAt { get; set; }

        /// <summary>Ngày thực hiện, định dạng: dd/MM/yyyy hh:mm:ss</summary>
        public string executionDate { get; set; }

        /// <summary>Kết quả trả về chi tiết</summary>
        public ResultDto result { get; set; }
    }

    // =============================================
    // TYPED RESPONSES (shorthand aliases)
    // =============================================

    public class GetBenNameResponse : BaseApiResponse<GetBenNameData> { }
    public class MakeTransferResponse : BaseApiResponse<MakeTransferData> { }
    public class QueryTransferResultResponse : BaseApiResponse<QueryTransferResultData> { }

    // =============================================
    // CONSTANTS
    // =============================================

    /// <summary>Loại tài khoản thụ hưởng</summary>
    public static class AccountType
    {
        public const string ACCOUNT = "ACCOUNT";
        public const string CARD = "CARD";
    }

    /// <summary>Kênh chuyển tiền</summary>
    public static class TransType
    {
        public const string FAST = "FAST";
        public const string INHOUSE = "INHOUSE";
        public const string IBPS = "IBPS";
    }

    /// <summary>Loại phí</summary>
    public static class FeeType
    {
        public const int SENDER = 1;
        public const int RECEIVER = 2;
    }

    /// <summary>Trạng thái giao dịch</summary>
    public static class TransactionStatus
    {
        public const string PENDING_APPROVAL = "PENDING_APPROVAL";
        public const string REJECTED = "REJECTED";
        public const string FAIL = "FAIL";
        public const string SUCCESS = "SUCCESS";
        public const string TIMEOUT = "TIMEOUT";
        public const string EXPIRED = "EXPIRED";
        public const string UNKNOWN = "UNKNOWN";
    }
}
