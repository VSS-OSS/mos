using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MOS.Integration.ZaloSms
{
    /// <summary>
    /// High level helper for sending Zalo messages using predefined templates from
    /// _Document/Zalo_SMS_Templates_list.md.
    ///
    /// All methods implement MODE 1 (Simple):
    ///   - code = 0 (Success) is treated as SENT_SUCCESS
    ///   - resend_sms is always enabled so that Zalo can fallback to SMS automatically
    ///   - The existing SMS gateway of MOS is <b>not</b> invoked here – the caller decides
    ///     whether to call it as a secondary fallback.
    ///
    /// This class is optional syntactic sugar around IZaloSmsService; it does not introduce
    /// any new external dependencies and can be ignored if the caller wants full control.
    /// </summary>
    public class ZaloTemplateService
    {
        private readonly IZaloSmsService _zaloSmsService;

        public ZaloTemplateService(IZaloSmsService zaloSmsService)
        {
            if (zaloSmsService == null) throw new ArgumentNullException("zaloSmsService");
            _zaloSmsService = zaloSmsService;
        }

        /// <summary>
        /// Template 490851 - Thông báo lịch tái khám.
        /// Params: [ho_ten], [ma_benh_nhan], [ngay_tai_kham], [khoa_kham]
        /// </summary>
        public Task<SendMessageResponse> SendReExaminationNotificationAsync(
            string phoneNumber,
            string patientName,
            string patientCode,
            string reExamDate,
            string departmentName,
            string fallbackSmsContent = null,
            string zaloTemplateId = null)
        {
            var data = new Dictionary<string, string>();
            data["ho_ten"]        = patientName ?? string.Empty;
            data["ma_benh_nhan"]  = patientCode ?? string.Empty;
            data["ngay_tai_kham"] = reExamDate ?? string.Empty;
            data["khoa_kham"]     = departmentName ?? string.Empty;

            var request = new SendMessageRequest
            {
                PhoneNumber       = phoneNumber,
                TemplateId        = String.IsNullOrEmpty(zaloTemplateId) ? ZaloTemplateIds.ReExaminationNotification : zaloTemplateId,
                TemplateData      = data,
                FallbackSmsContent= fallbackSmsContent,
                MessageType       = MessageType.Zns,
                UseUnicode        = true
            };

            return _zaloSmsService.SendMessageAsync(request);
        }

        /// <summary>
        /// Template 490853 - Thông báo còn X số thứ tự nữa đến lượt khám.
        /// Params: [ho_ten], [so_thu_tu], [ten_phong]
        /// </summary>
        public Task<SendMessageResponse> SendQueueNotificationAsync(
            string phoneNumber,
            string patientName,
            string queueNumber,
            string roomName,
            string fallbackSmsContent = null,
            string zaloTemplateId = null)
        {
            var data = new Dictionary<string, string>();
            data["ho_ten"]   = patientName ?? string.Empty;
            data["so_thu_tu"] = queueNumber ?? string.Empty;
            data["ten_phong"] = roomName ?? string.Empty;

            var request = new SendMessageRequest
            {
                PhoneNumber        = phoneNumber,
                TemplateId         = String.IsNullOrEmpty(zaloTemplateId) ? ZaloTemplateIds.VisitQueueNotification : zaloTemplateId,
                TemplateData       = data,
                FallbackSmsContent = fallbackSmsContent,
                MessageType        = MessageType.Zns,
                UseUnicode         = true
            };

            return _zaloSmsService.SendMessageAsync(request);
        }

        /// <summary>
        /// Template 490857 - Xác nhận hoàn tiền.
        /// Params: [ho_ten], [ma_benh_nhan], [so_tien], [hinh_thuc]
        /// </summary>
        public Task<SendMessageResponse> SendRefundNotificationAsync(
            string phoneNumber,
            string patientName,
            string patientCode,
            string amount,
            string method,
            string fallbackSmsContent = null,
            string zaloTemplateId = null)
        {
            var data = new Dictionary<string, string>();
            data["ho_ten"]       = patientName ?? string.Empty;
            data["ma_benh_nhan"] = patientCode ?? string.Empty;
            data["so_tien"]      = amount ?? string.Empty;
            data["hinh_thuc"]    = method ?? string.Empty;

        var request = new SendMessageRequest
            {
                PhoneNumber        = phoneNumber,
                TemplateId         = String.IsNullOrEmpty(zaloTemplateId) ? ZaloTemplateIds.RefundNotification : zaloTemplateId,
                TemplateData       = data,
                FallbackSmsContent = fallbackSmsContent,
                MessageType        = MessageType.Zns,
                UseUnicode         = true
            };

            return _zaloSmsService.SendMessageAsync(request);
        }

        /// <summary>
        /// Template 490858 - Thư cảm ơn sau khám/điều trị.
        /// Params: [ho_ten], [ma_benh_nhan]
        /// </summary>
        public Task<SendMessageResponse> SendThankYouAfterVisitAsync(
            string phoneNumber,
            string patientName,
            string patientCode,
            string fallbackSmsContent = null,
            string zaloTemplateId = null)
        {
            var data = new Dictionary<string, string>();
            data["ho_ten"]       = patientName ?? string.Empty;
            data["ma_benh_nhan"] = patientCode ?? string.Empty;

            var request = new SendMessageRequest
            {
                PhoneNumber        = phoneNumber,
                TemplateId         = String.IsNullOrEmpty(zaloTemplateId) ? ZaloTemplateIds.ThankYouAfterVisit : zaloTemplateId,
                TemplateData       = data,
                FallbackSmsContent = fallbackSmsContent,
                MessageType        = MessageType.Zns,
                UseUnicode         = true
            };

            return _zaloSmsService.SendMessageAsync(request);
        }

        /// <summary>
        /// Template 507444 - Đính chính lịch tái khám (nội dung theo đơn thuốc/bác sĩ).
        /// Params: [ho_ten], [sdt]
        /// </summary>
        public Task<SendMessageResponse> SendReExaminationCorrectionByPrescriptionAsync(
            string phoneNumber,
            string patientName,
            string patientPhone,
            string fallbackSmsContent = null,
            string zaloTemplateId = null)
        {
            var data = new Dictionary<string, string>();
            data["ho_ten"] = patientName ?? string.Empty;
            data["sdt"]    = patientPhone ?? phoneNumber ?? string.Empty;

            var request = new SendMessageRequest
            {
                PhoneNumber        = phoneNumber,
                TemplateId         = String.IsNullOrEmpty(zaloTemplateId) ? ZaloTemplateIds.ReExamCorrectionByPrescription : zaloTemplateId,
                TemplateData       = data,
                FallbackSmsContent = fallbackSmsContent,
                MessageType        = MessageType.Zns,
                UseUnicode         = true
            };

            return _zaloSmsService.SendMessageAsync(request);
        }

        /// <summary>
        /// Template 494359 - Xin lỗi do thử nghiệm thu tạm ứng viện phí.
        /// Params: [ho_ten], [sdt]
        /// </summary>
        public Task<SendMessageResponse> SendApologyForTempDepositAsync(
            string phoneNumber,
            string patientName,
            string patientPhone,
            string fallbackSmsContent = null,
            string zaloTemplateId = null)
        {
            var data = new Dictionary<string, string>();
            data["ho_ten"] = patientName ?? string.Empty;
            data["sdt"]    = patientPhone ?? phoneNumber ?? string.Empty;

            var request = new SendMessageRequest
            {
                PhoneNumber        = phoneNumber,
                TemplateId         = String.IsNullOrEmpty(zaloTemplateId) ? ZaloTemplateIds.ApologyTempDeposit : zaloTemplateId,
                TemplateData       = data,
                FallbackSmsContent = fallbackSmsContent,
                MessageType        = MessageType.Zns,
                UseUnicode         = true
            };

            return _zaloSmsService.SendMessageAsync(request);
        }

        /// <summary>
        /// Template 490879 - Thông báo kết quả CLS với mã kết quả.
        /// Params: [ho_ten], [ma_benh_nhan], [id_ketqua]
        /// </summary>
        public Task<SendMessageResponse> SendSubclinicalResultWithCodeAsync(
            string phoneNumber,
            string patientName,
            string patientCode,
            string resultId,
            string fallbackSmsContent = null,
            string zaloTemplateId = null)
        {
            var data = new Dictionary<string, string>();
            data["ho_ten"] = patientName ?? string.Empty;
            data["ma_benh_nhan"] = patientCode ?? string.Empty;
            data["id_ketqua"] = resultId ?? string.Empty;

            var request = new SendMessageRequest
            {
                PhoneNumber = phoneNumber,
                TemplateId = String.IsNullOrEmpty(zaloTemplateId) ? ZaloTemplateIds.SubclinicalResultWithCode : zaloTemplateId,
                TemplateData = data,
                FallbackSmsContent = fallbackSmsContent,
                MessageType = MessageType.Zns,
                UseUnicode = true
            };

            return _zaloSmsService.SendMessageAsync(request);
        }

        /// <summary>
        /// Template 516931 - Thông báo kết quả CLS với ngày thực hiện.
        /// Params: [ho_ten], [ma_benh_nhan], [thoi_gian], [id]
        /// </summary>
        public Task<SendMessageResponse> SendSubclinicalResultWithDateAsync(
            string serviceReqCode,
            string phoneNumber,
            string patientName,
            string patientCode,
            string performedDate,
            string resultId,
            string fallbackSmsContent = null,
            string zaloTemplateId = null)
        {
            var data = new Dictionary<string, string>();
            data["ho_ten"]       = patientName ?? string.Empty;
            data["ma_benh_nhan"] = patientCode ?? string.Empty;
            data["thoi_gian"]    = performedDate ?? string.Empty;
            data["id"]           = resultId ?? string.Empty;

            var request = new SendMessageRequest
            {
                Id                 = String.Format("{0}{1}","KQCLS",serviceReqCode),
                PhoneNumber        = phoneNumber,
                TemplateId         = String.IsNullOrEmpty(zaloTemplateId) ? ZaloTemplateIds.SubclinicalResultWithDate :zaloTemplateId,
                TemplateData       = data,
                FallbackSmsContent = fallbackSmsContent,
                MessageType        = MessageType.Zns,
                UseUnicode         = true
            };

            return _zaloSmsService.SendMessageAsync(request);
        }

        /// <summary>
        /// Template 514479 - Thông báo kết quả CLS không có ngày.
        /// Params: [ho_ten], [ma_benh_nhan], [id]
        /// </summary>
        public Task<SendMessageResponse> SendSubclinicalResultSimpleAsync(
            string serviceReqCode,
            string phoneNumber,
            string patientName,
            string patientCode,
            string resultId,
            string fallbackSmsContent = null,
            string zaloTemplateId = null)
        {
            var data = new Dictionary<string, string>();
            data["ho_ten"]       = patientName ?? string.Empty;
            data["ma_benh_nhan"] = patientCode ?? string.Empty;
            data["id"]           = resultId ?? string.Empty;

            var request = new SendMessageRequest
            {
                Id                 = String.Format("{0}{1}", "KQCLS", serviceReqCode),
                PhoneNumber        = phoneNumber,
                TemplateId         = String.IsNullOrEmpty(zaloTemplateId) ? ZaloTemplateIds.SubclinicalResultSimple : zaloTemplateId,
                TemplateData       = data,
                FallbackSmsContent = fallbackSmsContent,
                MessageType        = MessageType.Zns,
                UseUnicode         = true
            };

            return _zaloSmsService.SendMessageAsync(request);
        }

        /// <summary>
        /// Template 519714 - Thông báo kết quả CLS có năm sinh và ngày thực hiện.
        /// Params: [ho_ten], [nam_sinh], [ma_benh_nhan], [thoi_gian], [id]
        /// </summary>
        public Task<SendMessageResponse> SendSubclinicalResultWithBirthYearAsync(
            string serviceReqCode,
            string phoneNumber,
            string patientName,
            string birthYear,
            string patientCode,
            string performedDate,
            string resultId,
            string fallbackSmsContent = null,
            string zaloTemplateId = null)
        {
            var data = new Dictionary<string, string>();
            data["ho_ten"]       = patientName ?? string.Empty;
            data["nam_sinh"]     = birthYear ?? string.Empty;
            data["ma_benh_nhan"] = patientCode ?? string.Empty;
            data["thoi_gian"]    = performedDate ?? string.Empty;
            data["id"]           = resultId ?? string.Empty;

            var request = new SendMessageRequest
            {
                Id                 = String.Format("{0}{1}", "KQCLS", serviceReqCode),
                PhoneNumber        = phoneNumber,
                TemplateId         = String.IsNullOrEmpty(zaloTemplateId) ? ZaloTemplateIds.SubclinicalResultWithBirthYear : zaloTemplateId,
                TemplateData       = data,
                FallbackSmsContent = fallbackSmsContent,
                MessageType        = MessageType.Zns,
                UseUnicode         = true
            };

            return _zaloSmsService.SendMessageAsync(request);
        }

        /// <summary>
        /// Template 507346 - Đính chính lịch tái khám (xem sổ khám bệnh).
        /// Params: [ho_ten], [sdt]
        /// </summary>
        public Task<SendMessageResponse> SendReExaminationCorrectionByBookAsync(
            string phoneNumber,
            string patientName,
            string patientPhone,
            string fallbackSmsContent = null,
            string zaloTemplateId = null)
        {
            var data = new Dictionary<string, string>();
            data["ho_ten"] = patientName ?? string.Empty;
            data["sdt"]    = patientPhone ?? phoneNumber ?? string.Empty;

            var request = new SendMessageRequest
            {
                PhoneNumber        = phoneNumber,
                TemplateId         = String.IsNullOrEmpty(zaloTemplateId) ? ZaloTemplateIds.ReExamCorrectionByBook : zaloTemplateId,
                TemplateData       = data,
                FallbackSmsContent = fallbackSmsContent,
                MessageType        = MessageType.Zns,
                UseUnicode         = true
            };

            return _zaloSmsService.SendMessageAsync(request);
        }

        /// <summary>
        /// Template 497946 - Thông báo kết quả CLS với id nằm trong nội dung.
        /// Params: [ho_ten], [ma_benh_nhan], [id]
        /// </summary>
        public Task<SendMessageResponse> SendSubclinicalResultWithInlineIdAsync(
            string phoneNumber,
            string patientName,
            string patientCode,
            string resultId,
            string fallbackSmsContent = null,
            string zaloTemplateId = null)
        {
            var data = new Dictionary<string, string>();
            data["ho_ten"]       = patientName ?? string.Empty;
            data["ma_benh_nhan"] = patientCode ?? string.Empty;
            data["id"]           = resultId ?? string.Empty;

            var request = new SendMessageRequest
            {
                PhoneNumber        = phoneNumber,
                TemplateId         = String.IsNullOrEmpty(zaloTemplateId) ? ZaloTemplateIds.SubclinicalResultWithInlineId : zaloTemplateId,
                TemplateData       = data,
                FallbackSmsContent = fallbackSmsContent,
                MessageType        = MessageType.Zns,
                UseUnicode         = true
            };

            return _zaloSmsService.SendMessageAsync(request);
        }
    }
}