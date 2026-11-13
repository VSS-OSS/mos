using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.TDO
{
    public class NapasNotificationRequestTDO
    {
        public NapasHeaderTDO header { get; set; }
        public NapasPayloadTDO payload { get; set; }
    }

    public class NapasPayloadTDO
    {
        // 1. Trạng thái giao dịch: ACSP (Thành công), RJCT (Không thành công)
        public string status { get; set; } // Required

        // 2. Số tiền giao dịch
        public string amount { get; set; } // Required

        // 3. Thời gian giao dịch thanh toán thực tế
        public string transDateTime { get; set; } // Required

        // 4. Mã tài khoản VietQR (F103)
        public string id { get; set; } // Length: 19, Required

        // 5. Mã định danh tổ chức phát lệnh (TCPL)
        public string issueBank { get; set; } // Length: 6, Required

        // 6. Mã định danh tổ chức thụ hưởng (TCTH)
        public string beneficiaryBank { get; set; } // Optional

        // 7. Số tài khoản thực của đại lý
        public string realMerchantAccount { get; set; } // Optional, Length: 19

        // 8. Mã phân loại đại lý (MCC)
        public string mcc { get; set; } // Optional, Length: 4

        // 9. Số tài khoản nguồn của khách (xxx123456)
        public string sourceAccount { get; set; } // Required, Length: 19 (masked)

        // 10. Số lưu vết giao dịch
        public string systemTrace { get; set; } // Required, Length: 6

        // 11. Thời gian địa phương dạng hhmmss
        public string localTime { get; set; } // Optional, Length: 6

        // 12. Ngày giao dịch địa phương dạng MMDD
        public string localDate { get; set; } // Optional, Length: 4

        // 13. Mã thiết bị (terminal)
        public string terminalId { get; set; } // Optional, Length: 8

        // 14. Số tham chiếu giao dịch
        public string refId { get; set; } // Optional, Length: 8

        // 15. Định danh thông điệp
        public string caseId { get; set; } // MaxLength: 34, Required

        // 16. Thời gian khởi tạo thông điệp (ISO 8601 + offset, ví dụ: 2025-06-26T09:30:00+07:00)
        public string creationDateTime { get; set; } // Required
        
    }

    public class NapasNotificationResponseTDO
    {
        public string code { get; set; }
        public string message { get; set; }
        public NapasNotificationResponseTDO() { }
        public NapasNotificationResponseTDO(string code, string message)
        {
            this.code = code;
            this.message = message;
        }
    }

    public class NapasHeaderTDO
    {
        /// <summary>
        /// Định danh loại thông điệp (1 - paymentnotification,2 - investrequest,3 - investresponse,4 - reconciliationreport)
        /// </summary>
        public string MessageIdentifier { get; set; }

        /// <summary>
        /// Thời gian khởi tạo thông điệp theo ISO 8601 với offset (ví dụ: 2025-06-26T10:30:00+07:00)
        /// </summary>
        public string CreationDateTime { get; set; }

        /// <summary>
        /// Số định danh thông điệp theo format: YYYYMMDD{senderId}{serviceId}{refId}
        /// YYYYMMDD: Thời gian giao dịch
        /// senderId (String (6)): mã định danh TCTV
        /// serviceId: loại dịch vụ, nhận một trong các giá trị: 01: paymentnotification, 02: investigation, 03: reconciliationreport
        /// refId: chuỗi số 12 ký tự xác định thông điệp trong ngày
        /// </summary>
        public string SenderReference { get; set; }

        /// <summary>
        /// Mã định danh tổ chức gửi thông điệp (6 ký tự)
        /// </summary>
        public string SenderId { get; set; }

        /// <summary>
        /// Mã định danh tổ chức nhận thông điệp (6 ký tự)
        /// </summary>
        public string ReceiverId { get; set; }

        /// <summary>
        /// Chữ ký số - ký toàn bộ nội dung payload
        /// </summary>
        public string Signature { get; set; }

    }
}
