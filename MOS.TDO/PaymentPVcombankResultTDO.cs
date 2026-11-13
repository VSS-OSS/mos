using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.TDO
{
    public class PaymentPVcombankResultTDO
    {
        public PVcombankDataResult dataResult { get; set; }
        public bool verify_signature { get; set; }//Kết quả verify chữ ký PVcombank truyền sang: “true” or “false”.
    }
    public class PVcombankDataResult
    {
        public string message { get; set; }
        public string paymentStatus { get; set; }//Mã lỗi
    }
}
