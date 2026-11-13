using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.TDO
{
    public class PaymentPVcombankTDO
    {
        public string signature { get; set; }//Chữ ký của PVcombank
        public PaymentPVcombankDetail data { get; set; }
    }

    public class PaymentPVcombankDetail
    {
        public string account { get; set; }//Số tài khoản của đối tác
        public string currency { get; set; }//Đơn vị tiền tệ, mặc định là VND
        public string amount { get; set; }//Số tiền thanh toán
        public string tranDate { get; set; }//Thời gian giao dịch
        public string tranId { get; set; }//ID giao dịch (là duy nhất)
        public string description { get; set; }//TRANS_REQ_CODE (HIS_TRANS_REQ) của HIS
        public string requestId { get; set; }

    }
}
