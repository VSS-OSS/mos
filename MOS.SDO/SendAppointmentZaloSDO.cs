using System.Collections.Generic;

namespace MOS.SDO
{
    /// <summary>
    /// Input cho API SendAppointmentZalo: gửi tin nhắn Zalo nhắc tái khám.
    /// </summary>
    public class SendAppointmentZaloSDO
    {
        public List<long> TreatmentIds { get; set; }
        public string TemplateId { get; set; }
    }

    /// <summary>
    /// Kết quả tổng hợp của một lần gửi Zalo cho danh sách điều trị.
    /// </summary>
    public class SendAppointmentZaloResultSDO
    {
        public int TotalRequested { get; set; }
        public int TotalSuccess { get; set; }
        public int TotalFailed { get; set; }
        public List<SendAppointmentZaloItemSDO> Details { get; set; }

        public SendAppointmentZaloResultSDO()
        {
            Details = new List<SendAppointmentZaloItemSDO>();
        }
    }

    /// <summary>
    /// Chi tiết kết quả gửi cho một điều trị.
    /// </summary>
    public class SendAppointmentZaloItemSDO
    {
        public long TreatmentId { get; set; }
        public string PatientCode { get; set; }
        public string Phone { get; set; }
        public bool IsSuccess { get; set; }
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
    }

    /// <summary>
    /// Một item trong danh sách template trả về cho FE.
    /// </summary>
    public class ZaloTemplateItemSDO
    {
        public string TemplateId { get; set; }
        public string TemplateName { get; set; }
        public string Status { get; set; }
        public string Quality { get; set; }
        public string PreviewContent { get; set; }
    }

    public class GetZaloTemplatesResultSDO
    {
        public List<ZaloTemplateItemSDO> Templates { get; set; }

        public GetZaloTemplatesResultSDO()
        {
            Templates = new List<ZaloTemplateItemSDO>();
        }
    }
}
