using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.KioskRegister
{
    public class KioskUtil
    {
        public static readonly string MerchantId = ConfigurationManager.AppSettings["MOS.MANAGER.Kiosk.MerchantId"];
        public static readonly string Serectkey = ConfigurationManager.AppSettings["MOS.MANAGER.Kiosk.Serectkey"];
        public static readonly string IpAccept = ConfigurationManager.AppSettings["MOS.MANAGER.Kiosk.IpAccept"];
    }

    public enum KioskStatus
    {
        [Description("Thành công")]
        SUCCESSFUL,

        [Description("Giao dịch đã được thanh toán trước đó")]
        PAID,

        [Description("Giao dịch không hợp lệ")]
        TRANS_REQ_FAIL,

        [Description("Giao dịch không tìm thấy")]
        TRANS_REQ_MISSING,

        [Description("Số tiền không hợp lệ")]
        INVALID_AMOUNT,

        [Description("Giao dịch đã hết hạn thanh toán")]
        EXPIRED,

        [Description("Timeout chưa xác định được")]
        TIMEOUT_EXCEPTION,

        [Description("Bảo trì")]
        INVALID_SIGNATURE_PARTNER,

        [Description("Lỗi timeout kết nối hệ thống")]
        TIMEOUT
    }

    public static class KioskStatusCode
    {
        public static readonly Dictionary<KioskStatus, string> Codes = new Dictionary<KioskStatus, string>()
        {
            { KioskStatus.SUCCESSFUL, "00" },
            { KioskStatus.PAID, "01" },
            { KioskStatus.TRANS_REQ_FAIL, "02" },
            { KioskStatus.TRANS_REQ_MISSING, "03" },
            { KioskStatus.INVALID_AMOUNT, "04" },
            { KioskStatus.EXPIRED, "05" },
            { KioskStatus.TIMEOUT_EXCEPTION, "08" },
            { KioskStatus.INVALID_SIGNATURE_PARTNER, "09" },
            { KioskStatus.TIMEOUT, "999" }
        };

        /// <summary>
        /// Lấy mã code từ enum
        /// </summary>
        public static string GetCode(KioskStatus status) { return Codes[status]; }

        public static KioskStatus? FromCode(string code)
        {
            return Codes.FirstOrDefault(kv => kv.Value == code).Key;
        }

        public static string GetEnumDescription(Enum value)
        {
            var field = value.GetType().GetField(value.ToString());
            var attr = field.GetCustomAttributes(typeof(DescriptionAttribute), false).FirstOrDefault() as DescriptionAttribute;
            return attr.Description ?? value.ToString();
        }
    }

}
