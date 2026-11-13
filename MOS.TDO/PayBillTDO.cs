using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.TDO
{
    public class PayBillTDO
    {
        public string transId { get; set; }
        public DateTime transDate { get; set; }
        public string key { get; set; }
        public string requestId { get; set; }
        public long amount { get; set; }
        public string checksum { get; set; }
    }
}
