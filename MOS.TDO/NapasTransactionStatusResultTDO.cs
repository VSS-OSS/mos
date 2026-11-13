using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.TDO
{
    public class NapasTransactionStatusResultTDO
    {
        public string caseId { get; set; }                // Định danh thông điệp
        public string creationDateTime { get; set; }      // Thời gian khởi tạo
        public string id { get; set; }                    // 19 ký tự tài khoản
        public string transDateTime { get; set; }         // Thời gian thực hiện giao dịch
        public decimal amount { get; set; }               // Số tiền giao dịch
        public string issueBank { get; set; }             // Mã định danh TCPL
        public string status { get; set; }                // Trạng thái (ACSP/RJCT)
        public string beneficiaryBank { get; set; }       // Định danh ngân hàng thụ hưởng
        public string realMerchantAccount { get; set; }   // Số tài khoản thực của đại lý
        public string mcc { get; set; }                   // Mã MCC
        public string sourceAccount { get; set; }         // Tài khoản nguồn (ẩn 6 ký tự đầu)
        public string systemTrace { get; set; }           // Số lưu vết giao dịch
        public string localTime { get; set; }             // Thời gian giao dịch (hhmmss)
        public string localDate { get; set; }             // Ngày tháng giao dịch (MMDD)
        public string terminalId { get; set; }            // Mã thiết bị
        public string refId { get; set; }                 // Số tham chiếu giao dịch
    }
    public class NapasErrorResultTDO
    {
        public string Code { get; set; }
        public string Message { get; set; }
    }
}
