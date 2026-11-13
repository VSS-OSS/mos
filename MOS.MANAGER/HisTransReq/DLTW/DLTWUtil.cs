using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;

namespace MOS.MANAGER.HisTransReq.DLTW
{
    //var status = HISPaymentStatus.Paid;
    //string ten = status.GetDescription();   // "Đã thanh toán"
    //int ma = (int)status;                    // 2
    public static class DLTWEnumExtensions
    {
        public static string GetDescription(this Enum value)
        {
            FieldInfo field = value.GetType().GetField(value.ToString());
            if (field == null) return value.ToString();

            var attr = (DescriptionAttribute)Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute));
            return attr != null ? attr.Description : value.ToString();
        }
    }

    public enum HISPaymentStatus
    {
        /// <summary>Chờ thanh toán - Giao dịch vừa được tạo, chờ khách hàng quét mã/thanh toán.</summary>
        [Description("Chờ thanh toán")]
        Pending = 1,

        /// <summary>Đã thanh toán - Khách hàng đã thanh toán thành công.</summary>
        [Description("Đã thanh toán")]
        Paid = 2,

        /// <summary>Thanh toán thất bại - Giao dịch không thành công (lỗi thẻ, hủy, v.v...).</summary>
        [Description("Thanh toán thất bại")]
        Failed = 3,

        /// <summary>Đã yêu cầu hoàn tiền - Đã ghi nhận yêu cầu hoàn tiền của khách hàng/hệ thống.</summary>
        [Description("Đã yêu cầu hoàn tiền")]
        RefundRequested = 4,

        /// <summary>Đang xử lý hoàn tiền - Giao dịch đang trong quá trình xét duyệt hoàn tiền.</summary>
        [Description("Đang xử lý hoàn tiền")]
        RefundProcessing = 5,

        /// <summary>Đã gửi lệnh hoàn tiền sang NH - Lệnh hoàn tiền đã được chuyển cho Ngân hàng/Đối tác xử lý.</summary>
        [Description("Đã gửi lệnh hoàn tiền sang NH")]
        RefundSentToBank = 6,

        /// <summary>Đã hoàn tiền - Đã hoàn tiền toàn bộ thành công cho khách hàng.</summary>
        [Description("Đã hoàn tiền")]
        Refunded = 7,

        /// <summary>Hoàn tiền một phần - Đã hoàn một phần số tiền của giao dịch.</summary>
        [Description("Hoàn tiền một phần")]
        PartiallyRefunded = 8,

        /// <summary>Đã hủy - Giao dịch bị hủy bỏ trước khi thanh toán.</summary>
        [Description("Đã hủy")]
        Cancelled = 9,

        /// <summary>Hết hạn - Mã QR/Link thanh toán đã hết thời gian hiệu lực.</summary>
        [Description("Hết hạn")]
        Expired = 10,

        /// <summary>Đang xử lý - Giao dịch đang được xử lý trung gian.</summary>
        [Description("Đang xử lý")]
        Processing = 11,

        /// <summary>Tạm giữ - Giao dịch bị tạm giữ để xác minh.</summary>
        [Description("Tạm giữ")]
        OnHold = 12,

        /// <summary>Bị yêu cầu hoàn tiền - Ngân hàng phát hành yêu cầu truy đòi lại tiền (Chargeback).</summary>
        [Description("Bị yêu cầu hoàn tiền")]
        Chargeback = 13
    }
}
