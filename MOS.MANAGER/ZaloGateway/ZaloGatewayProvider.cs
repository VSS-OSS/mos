using Inventec.Common.Logging;
using MOS.Integration.ZaloSms;
using MOS.Integration.ZaloSms.Gateway;
using MOS.MANAGER.Config;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.ZaloGateway
{
    /// <summary>
    /// Lớp gom DUY NHẤT cho việc chọn nhà cung cấp Zalo theo MOS.SMS.ZALO_ENABLE (1 OneSMS, 2 FNS, 3 Zenify):
    /// kiểm tra bật, kiểm tra thông tin kết nối, dựng gateway. Các luồng nghiệp vụ (nhắc tái khám thủ công/tự động,
    /// lấy mẫu tin, thông báo hóa đơn) chỉ gọi lớp này; thêm nhà cung cấp mới chỉ cần thêm 1 nhánh ở đây.
    /// Lưu ý: luồng kết quả CLS (SmsSubclinicalResultNotifyThreadSender) cố ý KHÔNG dùng lớp này.
    /// </summary>
    internal static class ZaloGatewayProvider
    {
        internal const string ERROR_MISSING_CREDENTIAL = "MISSING_CREDENTIAL";
        internal const string ERROR_INVALID_CONFIG = "INVALID_CONFIG";
        private const int MAX_ZENIFY_TIMEOUT_SECONDS = 300;

        /// <summary>Chế độ đang cấu hình (đọc qua SmsCFG.ZALO_MODE, giữ quy tắc cũ "true" = 1).</summary>
        internal static int Mode
        {
            get { return SmsCFG.ZALO_MODE; }
        }

        internal static bool IsEnabled(int zaloMode)
        {
            return ZaloGatewayFactory.IsSupportedMode(zaloMode);
        }

        internal static string GatewayName(int zaloMode)
        {
            switch (zaloMode)
            {
                case ZaloGatewayFactory.MODE_ONESMS: return "OneSMS";
                case ZaloGatewayFactory.MODE_FNS: return "FNS";
                case ZaloGatewayFactory.MODE_ZENIFY: return "Zenify";
                default: return "OFF";
            }
        }

        /// <summary>
        /// Kiểm tra đủ thông tin kết nối của nhà cung cấp đang chọn. Thiếu thì trả MISSING_CREDENTIAL + câu báo lỗi
        /// (giữ nguyên câu cũ của OneSMS/FNS). Mỗi luồng tự trả lỗi theo kênh của mình.
        /// </summary>
        internal static bool TryValidateCredentials(int zaloMode, out string errorCode, out string errorMessage)
        {
            errorCode = null;
            errorMessage = null;
            switch (zaloMode)
            {
                case ZaloGatewayFactory.MODE_ONESMS:
                    if (string.IsNullOrWhiteSpace(SmsCFG.CONEK_USERNAME) || string.IsNullOrWhiteSpace(SmsCFG.CONEK_PASSWORD))
                    {
                        errorMessage = "Thiếu cấu hình OneSMS (CONEK_USERNAME/CONEK_PASSWORD)";
                    }
                    break;
                case ZaloGatewayFactory.MODE_FNS:
                    if (string.IsNullOrWhiteSpace(SmsCFG.FNS_APP_ID) || string.IsNullOrWhiteSpace(SmsCFG.FNS_SECRET_KEY))
                    {
                        errorMessage = "Thiếu cấu hình FNS (FNS_CONFIG: APP_ID/SECRET)";
                    }
                    break;
                case ZaloGatewayFactory.MODE_ZENIFY:
                    if (string.IsNullOrWhiteSpace(SmsCFG.ZENIFY_API_KEY) || string.IsNullOrWhiteSpace(SmsCFG.ZENIFY_API_SECRET)
                        || string.IsNullOrWhiteSpace(SmsCFG.ZENIFY_OA_ID))
                    {
                        errorMessage = "Thiếu cấu hình Zenify (ZENIFY_CONFIG: API_KEY/API_SECRET/OA_ID)";
                    }
                    else
                    {
                        errorMessage = ValidateZenifyConfigFormat();
                        if (errorMessage != null) errorCode = ERROR_INVALID_CONFIG;
                    }
                    break;
            }

            if (errorMessage == null) return true;
            if (errorCode == null) errorCode = ERROR_MISSING_CREDENTIAL;
            LogSystem.Warn("ZaloGatewayProvider: " + errorMessage);
            return false;
        }

        /// <summary>
        /// Kiểm các giá trị trong ZENIFY_CONFIG mà gateway Zenify không dùng được nếu sai (BASE_URL, SEND_PATH, TIMEOUT),
        /// để báo câu dễ hiểu thay vì lỗi thô của .NET (VD "Invalid URI..."). Hợp lệ thì trả null.
        /// </summary>
        private static string ValidateZenifyConfigFormat()
        {
            string baseUrl = SmsCFG.ZENIFY_BASE_URL;
            if (!string.IsNullOrWhiteSpace(baseUrl))
            {
                Uri uri;
                if (!Uri.TryCreate(baseUrl.Trim(), UriKind.Absolute, out uri)
                    || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
                {
                    return "Cấu hình Zenify sai (ZENIFY_CONFIG: BASE_URL phải là địa chỉ đầy đủ, ví dụ " + ZenifyZnsOptions.DEFAULT_BASE_URL + ")";
                }
            }

            string sendPath = SmsCFG.ZENIFY_SEND_PATH;
            if (!string.IsNullOrWhiteSpace(sendPath)
                && !Uri.IsWellFormedUriString(sendPath.Trim().TrimStart('/'), UriKind.Relative))
            {
                return "Cấu hình Zenify sai (ZENIFY_CONFIG: SEND_PATH phải là đường dẫn, ví dụ " + ZenifyZnsOptions.DEFAULT_SEND_PATH + ")";
            }

            string timeout = SmsCFG.ZENIFY_TIMEOUT_TEXT;
            if (!string.IsNullOrWhiteSpace(timeout))
            {
                int seconds;
                if (!int.TryParse(timeout.Trim(), out seconds) || seconds < 1 || seconds > MAX_ZENIFY_TIMEOUT_SECONDS)
                {
                    return "Cấu hình Zenify sai (ZENIFY_CONFIG: TIMEOUT phải là số giây từ 1 đến " + MAX_ZENIFY_TIMEOUT_SECONDS + ")";
                }
            }
            return null;
        }

        /// <summary>
        /// Dựng gateway cho chế độ đang chọn. Gọi sau IsEnabled + TryValidateCredentials. Bên gọi phải Dispose.
        /// </summary>
        internal static IZaloMessageGateway Create(int zaloMode)
        {
            IZaloLogger logger = new LogSystemZaloLogger();
            ZaloSmsOptions oneSmsOptions = null;
            FnsZnsOptions fnsOptions = null;
            ZenifyZnsOptions zenifyOptions = null;

            if (zaloMode == ZaloGatewayFactory.MODE_ONESMS)
            {
                oneSmsOptions = new ZaloSmsOptions();
                if (!string.IsNullOrWhiteSpace(SmsCFG.ZALO_API_BASE_URL)) oneSmsOptions.BaseUrl = SmsCFG.ZALO_API_BASE_URL;
                oneSmsOptions.Username = SmsCFG.CONEK_USERNAME;
                oneSmsOptions.Password = SmsCFG.CONEK_PASSWORD;
                oneSmsOptions.BrandName = SmsCFG.ZALO_BRANDNAME;
                oneSmsOptions.BrandNameSms = SmsCFG.ZALO_BRANDNAME_SMS;
                oneSmsOptions.EnableResendSms = false;
            }
            else if (zaloMode == ZaloGatewayFactory.MODE_FNS)
            {
                fnsOptions = new FnsZnsOptions();
                fnsOptions.AppId = SmsCFG.FNS_APP_ID;
                fnsOptions.SecretKey = SmsCFG.FNS_SECRET_KEY;
                fnsOptions.BaseUrl = SmsCFG.FNS_BASE_URL;
            }
            else if (zaloMode == ZaloGatewayFactory.MODE_ZENIFY)
            {
                zenifyOptions = new ZenifyZnsOptions();
                zenifyOptions.ApiKey = SmsCFG.ZENIFY_API_KEY;
                zenifyOptions.ApiSecret = SmsCFG.ZENIFY_API_SECRET;
                zenifyOptions.OaId = SmsCFG.ZENIFY_OA_ID;
                if (!string.IsNullOrWhiteSpace(SmsCFG.ZENIFY_BASE_URL)) zenifyOptions.BaseUrl = SmsCFG.ZENIFY_BASE_URL;
                if (!string.IsNullOrWhiteSpace(SmsCFG.ZENIFY_SEND_PATH)) zenifyOptions.SendPath = SmsCFG.ZENIFY_SEND_PATH;
                if (!string.IsNullOrWhiteSpace(SmsCFG.ZENIFY_PHONE_FORMAT)) zenifyOptions.PhoneFormat = SmsCFG.ZENIFY_PHONE_FORMAT;
                if (SmsCFG.ZENIFY_TIMEOUT > 0) zenifyOptions.TimeoutSeconds = SmsCFG.ZENIFY_TIMEOUT;
                zenifyOptions.Dlr = SmsCFG.ZENIFY_DLR;
                // Zenify không có API liệt kê mẫu: lấy từ MOS.SMS.ZENIFY_TEMPLATES, bổ sung dự phòng từ MOS.SMS.ZALO_TEMPLATE_IDS.
                string templatesConfigError;
                zenifyOptions.Templates = ZenifyTemplateConfig.Build(SmsCFG.ZENIFY_TEMPLATES, SmsCFG.ZALO_TEMPLATE_IDS, logger, out templatesConfigError);
                zenifyOptions.TemplatesConfigError = templatesConfigError;
            }

            return ZaloGatewayFactory.Create(zaloMode, oneSmsOptions, fnsOptions, zenifyOptions, logger);
        }

        /// <summary>
        /// Chế độ Zenify mà chưa khai ánh xạ tên tham số thì tin gửi theo tên mặc định của HIS, gần như chắc chắn
        /// bị Zalo từ chối vì sai tên tham số mẫu: ghi log cảnh báo để người cấu hình dễ tra.
        /// </summary>
        internal static void WarnIfMissingParamMapping(int zaloMode, Dictionary<string, string> mapping, string configKey)
        {
            if (zaloMode == ZaloGatewayFactory.MODE_ZENIFY && (mapping == null || mapping.Count == 0))
            {
                LogSystem.Warn("ZaloGatewayProvider: ZALO_ENABLE=3 (Zenify) nhung chua khai " + configKey
                    + " -> gui theo ten tham so mac dinh cua HIS, Zalo co the tu choi vi sai ten tham so mau.");
            }
        }
    }
}
