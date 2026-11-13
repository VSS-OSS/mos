using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.Base.IntegrationError
{
    /// <summary>
    /// Đưa thông báo lỗi tích hợp (đã gắn nguồn lỗi) vào CommonParam trả về máy trạm (vCong 62522).
    /// Dùng thay MessageUtil.SetMessage(param, en) tại chỗ biết nguyên nhân lỗi khi gọi đối tác:
    /// vẫn ghi MessageCode của en (máy trạm nào đang so mã vẫn chạy), còn câu hiển thị thì mở đầu bằng câu của en
    /// rồi tới nguồn lỗi, người cần liên hệ và nguyên văn lỗi.
    /// </summary>
    public static class IntegrationErrorUtil
    {
        /// <summary>Thêm 1 thông báo (thường đã dựng bằng IntegrationErrorMessage) vào param, bỏ trùng.</summary>
        public static string Add(CommonParam param, string message)
        {
            try
            {
                if (param == null || String.IsNullOrWhiteSpace(message)) return message;
                if (param.Messages == null) param.Messages = new List<string>();
                if (!param.Messages.Contains(message)) param.Messages.Add(message);
                LogSystem.Warn("Loi tich hop (vCong62522): " + message);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return message;
        }

        /// <summary>Nguồn lỗi đã biết + chi tiết (nguyên văn đối tác trả về / mô tả kỹ thuật).</summary>
        public static string SetMessage(CommonParam param, MOS.LibraryMessage.Message.Enum en, ErrorSource source, IntegrationPartner partner, string detail)
        {
            string headline = TakeHeadline(param, en);
            return Add(param, IntegrationErrorMessage.Build(source, partner, headline, detail));
        }

        /// <summary>Lỗi phát sinh khi gọi đối tác (exception): tự phân loại nguồn lỗi.</summary>
        public static string SetException(CommonParam param, MOS.LibraryMessage.Message.Enum en, IntegrationPartner partner, Exception ex)
        {
            string headline = TakeHeadline(param, en);
            return Add(param, IntegrationErrorMessage.FromException(ex, partner, null, headline));
        }

        /// <summary>
        /// Đối tác phản hồi nhưng báo không thành công (mã lỗi + mô tả của họ). apiMessage rỗng → coi như không nhận được phản hồi.
        /// </summary>
        public static string SetPartnerError(CommonParam param, MOS.LibraryMessage.Message.Enum en, IntegrationPartner partner, string apiMessage)
        {
            string headline = TakeHeadline(param, en);
            return Add(param, IntegrationErrorMessage.PartnerError(partner, apiMessage, headline));
        }

        /// <summary>Đăng nhập/lấy token đối tác thất bại.</summary>
        public static string SetLoginError(CommonParam param, MOS.LibraryMessage.Message.Enum en, IntegrationPartner partner, string apiMessage)
        {
            string headline = TakeHeadline(param, en);
            string msg = IntegrationErrorMessage.LoginError(partner, apiMessage);
            return Add(param, PrefixHeadline(msg, headline));
        }

        /// <summary>Thiếu/sai cấu hình kết nối tại viện.</summary>
        public static string SetConfigError(CommonParam param, MOS.LibraryMessage.Message.Enum en, IntegrationPartner partner, string summary)
        {
            string headline = TakeHeadline(param, en);
            return Add(param, IntegrationErrorMessage.ConfigError(partner, IntegrationErrorMessage.JoinHeadline(headline, summary)));
        }

        /// <summary>Không nhận được phản hồi từ đối tác (kết quả null/rỗng).</summary>
        public static string SetNoResponse(CommonParam param, MOS.LibraryMessage.Message.Enum en, IntegrationPartner partner, string action)
        {
            string headline = TakeHeadline(param, en);
            return Add(param, PrefixHeadline(IntegrationErrorMessage.NoResponse(partner, action), headline));
        }

        /// <summary>
        /// Lấy câu của en theo ngôn ngữ của param làm câu mở đầu, ghi MessageCode,
        /// và bỏ câu thường của en nếu đã có trong param.Messages (tránh hiện 2 lần).
        /// </summary>
        private static string TakeHeadline(CommonParam param, MOS.LibraryMessage.Message.Enum en)
        {
            string headline = null;
            try
            {
                headline = MessageUtil.GetMessage(en, param != null ? param.LanguageCode : null);
                if (param != null)
                {
                    if (param.MessageCodes == null) param.MessageCodes = new List<string>();
                    string code = Enum.GetName(typeof(MOS.LibraryMessage.Message.Enum), en);
                    if (code != null && !param.MessageCodes.Contains(code)) param.MessageCodes.Add(code);
                    if (headline != null && param.Messages != null) param.Messages.Remove(headline);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return headline;
        }

        /// <summary>Chèn câu nghiệp vụ vào sau nhãn "[...] " của thông báo đã dựng.</summary>
        private static string PrefixHeadline(string built, string headline)
        {
            if (String.IsNullOrWhiteSpace(headline) || String.IsNullOrWhiteSpace(built)) return built;
            int i = built.IndexOf("] ", StringComparison.Ordinal);
            if (i < 0 || !built.StartsWith("[")) return built;
            string h = headline.Trim().TrimEnd('.');
            if (built.Contains(h)) return built;
            return built.Substring(0, i + 2) + h + ": " + built.Substring(i + 2);
        }
    }
}
