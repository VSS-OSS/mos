using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.BankHub.Models
{
    // =============================================
    // REQUEST MODELS
    // =============================================

    /// <summary>
    /// Request: Lấy tên người thụ hưởng
    /// POST /bank-hub/money-transfer/v1.0/get-ben-name
    /// </summary>
    public class GetBenNameRequest
    {
        /// <summary>Số tài khoản (Mandatory)</summary>
        public string accountNumber { get; set; }

        /// <summary>Loại thông tin cần truy vấn. Giá trị: ACCOUNT (Mandatory)</summary>
        public string accountType { get; set; }

        /// <summary>Mã ngân hàng, ví dụ: MB (Mandatory)</summary>
        public string bankCode { get; set; }
    }

    /// <summary>
    /// Request: Tạo giao dịch chuyển tiền đơn
    /// POST /bank-hub/money-transfer/v1.0/make-transfer
    /// </summary>
    public class MakeTransferRequest
    {
        /// <summary>Số tài khoản nguồn. Định dạng: chữ số (0-9), chữ cái (A-Z). Maxlength: 34 (Mandatory)</summary>
        public string sourceAccount { get; set; }

        /// <summary>Số tiền chuyển. Định dạng: số nguyên. Max: 99,999,999,999,999 (Mandatory)</summary>
        public long amount { get; set; }

        /// <summary>Mã bankcode của NH thụ hưởng (Mandatory)</summary>
        public string benBankCode { get; set; }

        /// <summary>Số tài khoản thụ hưởng. Maxlength: 34 (Mandatory)</summary>
        public string benAccount { get; set; }

        /// <summary>Tên người thụ hưởng. Maxlength: 140 (Mandatory)</summary>
        public string benName { get; set; }

        /// <summary>Loại tài khoản thụ hưởng: ACCOUNT | CARD (Mandatory)</summary>
        public string benAccountType { get; set; }

        /// <summary>Nội dung chuyển tiền. Maxlength: 200 (Mandatory)</summary>
        public string description { get; set; }

        /// <summary>Phí chuyển tiền: 1 = người chuyển chịu, 2 = người nhận chịu (Mandatory)</summary>
        public int feeType { get; set; }

        /// <summary>Kênh chuyển tiền: FAST | INHOUSE | IBPS (Optional - nếu không truyền MB tự động phân kênh)</summary>
        public string transType { get; set; }
    }

    /// <summary>
    /// Request: Truy vấn kết quả giao dịch chuyển tiền đơn
    /// POST /bank-hub/money-transfer/v1.0/query-result-transfer
    /// </summary>
    public class QueryTransferResultRequest
    {
        /// <summary>Số tham chiếu giao dịch (MB trả ra ở phần tạo lệnh) (Mandatory)</summary>
        public string refNo { get; set; }
    }
}
