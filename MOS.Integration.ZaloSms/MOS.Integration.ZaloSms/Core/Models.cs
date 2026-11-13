using System;
using System.Collections.Generic;

namespace MOS.Integration.ZaloSms
{
    /// <summary>
    /// Message type used for type_send parameter (1=Follower, 2=ZNS, 3=Combined).
    /// </summary>
    public enum MessageType
    {
        Follower = 1,
        Zns = 2,
        Combined = 3
    }

    /// <summary>
    /// High level delivery status mapped from Zalo dlvr_status.
    /// </summary>
    public enum DeliveryStatus
    {
        Unknown = 0,
        Sent = 1,
        Delivered = 2,
        Pending = 3,
        RetryEligible = 4,
        Failed = 5
    }

    /// <summary>
    /// Request model used by IZaloSmsService.SendMessageAsync.
    /// </summary>
    public sealed class SendMessageRequest
    {
        public string Id { get; set; }

        /// <summary>
        /// Phone number in local or international format (e.g. 0987..., +84987...).
        /// </summary>
        public string PhoneNumber { get; set; }

        /// <summary>
        /// Zalo template id provided by CONEK.
        /// </summary>
        public string TemplateId { get; set; }

        /// <summary>
        /// Template parameters, must match template definition.
        /// </summary>
        public IDictionary<string, string> TemplateData { get; set; }

        /// <summary>
        /// Optional fallback SMS content when Zalo fails.
        /// </summary>
        public string FallbackSmsContent { get; set; }

        /// <summary>
        /// Message type, default ZNS.
        /// </summary>
        public MessageType MessageType { get; set; }

        /// <summary>
        /// Whether to use Unicode; default true.
        /// </summary>
        public bool UseUnicode { get; set; }

        /// <summary>
        /// Per-request timeout in seconds (optional, 0 to use global).
        /// </summary>
        public int TimeoutSeconds { get; set; }

        public SendMessageRequest()
        {
            Id = Guid.NewGuid().ToString();
            TemplateData = new Dictionary<string, string>();
            MessageType = MessageType.Zns;
            UseUnicode = true;
            TimeoutSeconds = 30;
        }
    }

    /// <summary>
    /// Response model returned by IZaloSmsService.SendMessageAsync.
    /// </summary>
    public sealed class SendMessageResponse
    {
        public string Id { get; set; }
        public bool Success { get; set; }
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
        public string ChannelUsed { get; set; }
        public DateTime SentTime { get; set; }
    }

    /// <summary>
    /// Delivery status response when checking status or mapping webhook payloads.
    /// </summary>
    public sealed class StatusResponse
    {
        public string ErrorCode { get; set; }
        public string Message { get; set; }
        public string ReferentId { get; set; }
        public DeliveryStatus DeliveryStatus { get; set; }
        public int RawDeliveryStatus { get; set; }
        public string ReceiveResult { get; set; }
    }

    /// <summary>
    /// Response for GetTemplatesAsync.
    /// </summary>
    public sealed class GetTemplatesResponse
    {
        public bool Success { get; set; }
        public string ErrorCode { get; set; }
        public string Message { get; set; }
        public IList<ZaloTemplate> Templates { get; set; }

        public GetTemplatesResponse()
        {
            Templates = new List<ZaloTemplate>();
        }
    }

    /// <summary>
    /// Zalo template information (ID and metadata as returned by OneSMS GetTemplateZaloByOa).
    /// </summary>
    public sealed class ZaloTemplate
    {
        public int TemplateId { get; set; }

        /// <summary>Mã mẫu dạng chuỗi (Zenify: mã mẫu không chắc là số). OneSMS/FNS để trống, dùng TemplateId.</summary>
        public string TemplateCode { get; set; }

        public string Content { get; set; }
        public string Param { get; set; }

        /// <summary>Chất lượng gửi tin của template (HIGH / MEDIUM / LOW / UNDEFINED). Lấy từ API chi tiết template.</summary>
        public string Quality { get; set; }
    }

    /// <summary>
    /// Strongly-typed identifiers for known Zalo templates used by the MOS system.
    /// The values must match template_id defined in _Document/Zalo_SMS_Templates_list.md.
    /// </summary>
    public static class ZaloTemplateIds
    {
        /// <summary>Thông báo lịch tái khám: [ho_ten], [ma_benh_nhan], [ngay_tai_kham], [khoa_kham]</summary>
        public const string ReExaminationNotification = "490851";

        /// <summary>Thông báo lượt khám: [ho_ten], [so_thu_tu], [ten_phong]</summary>
        public const string VisitQueueNotification = "490853";

        /// <summary>Thông báo kết quả CLS: [ho_ten], [ma_benh_nhan], [id_ketqua]</summary>
        public const string SubclinicalResultWithCode = "490879";

        /// <summary>Xác nhận hoàn tiền: [ho_ten], [ma_benh_nhan], [so_tien], [hinh_thuc]</summary>
        public const string RefundNotification = "490857";

        /// <summary>Cảm ơn sử dụng dịch vụ: [ho_ten], [ma_benh_nhan]</summary>
        public const string ThankYouAfterVisit = "490858";

        /// <summary>Đính chính lịch tái khám (theo đơn thuốc/bác sĩ): [ho_ten], [sdt]</summary>
        public const string ReExamCorrectionByPrescription = "507444";

        /// <summary>Xin lỗi do thử nghiệm thu tạm ứng viện phí: [ho_ten], [sdt]</summary>
        public const string ApologyTempDeposit = "494359";

        /// <summary>Thông báo kết quả CLS có ngày: [ho_ten], [ma_benh_nhan], [thoi_gian], [id]</summary>
        public const string SubclinicalResultWithDate = "516931";

        /// <summary>Thông báo kết quả CLS (không có ngày): [ho_ten], [ma_benh_nhan], [id]</summary>
        public const string SubclinicalResultSimple = "514479";

        /// <summary>Thông báo kết quả CLS có năm sinh + ngày: [ho_ten], [nam_sinh], [ma_benh_nhan], [thoi_gian], [id]</summary>
        public const string SubclinicalResultWithBirthYear = "519714";

        /// <summary>Đính chính lịch tái khám (xem theo sổ khám): [ho_ten], [sdt]</summary>
        public const string ReExamCorrectionByBook = "507346";

        /// <summary>Thông báo kết quả CLS có id trong nội dung: [ho_ten], [ma_benh_nhan], [id]</summary>
        public const string SubclinicalResultWithInlineId = "497946";
    }
}
