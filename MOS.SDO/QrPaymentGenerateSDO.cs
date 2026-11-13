using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class QrPaymentCancelSDO
    {
        public string Bank { get; set; }
        public string BankConfig { get; set; }
        public long? TransReqId { get; set; }
    }

}
