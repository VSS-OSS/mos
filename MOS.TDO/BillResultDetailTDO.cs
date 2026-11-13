using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.TDO
{
    public class BillResultDetailTDO
    {
        public string message { get; set; }
        public string status { get; set; }
        public string _id { get; set; }
        public string code { get; set; }
        public long __v { get; set; }
        public long amountPaid { get; set; }
        public DateTime createdAt { get; set; }
        public CustomerInfo customerInfo { get; set; }
        public List<ItemDetail> items { get; set; }
        public DateTime updatedAt { get; set; }//Thời gian cập nhật cuối cùng. Thời gian sửa(MODIFY_TIME)
        public long amountDue { get; set; }//Số tiền phải thanh toán. Số tiền yêu cầu giao dịch(AMOUNT trong HIS_TRANS_REQ)
        public long amountRemaining { get; set; }//Số tiền còn lại phải thanh toán. Số tiền yêu cầu giao dịch(AMOUNT trong HIS_TRANS_REQ)
    }

    public class CustomerInfo
    {
        public string _id { get; set; }
        public string customerId { get; set; }//Mã bệnh nhân
        public string name { get; set; }//Họ tên khách hàng
        public string address { get; set; }//Địa chỉ khách hàng(TDL_PATIENT_ADDRESS trong HIS_TREATMENT)
        public string cmtCccd { get; set; }//Số chứng minh thư/CCCD của khách hàng(TDL_PATIENT_CCCD_NUMBER/TDL_PATIENT_CMND_NUMBER trong HIS_TREATMENT)
    }

    public class ItemDetail
    {
        public string _id { get; set; }
        public string priceId { get; set; }
        public long quantity { get; set; }//Số lượng
        public string productCode { get; set; }//Mã sản phẩm. Giá trị “TTQR”
        public string productId { get; set; }//Id sản phẩm
        public string productName { get; set; }//Tên sản phẩm
        public long unitAmount { get; set; }//Đơn giá. Số tiền yêu cầu giao dịch(AMOUNT trong HIS_TRANS_REQ)
        public string unitLabel { get; set; }//Đơn vị tính. Giá trị “Lần”
    }
}
