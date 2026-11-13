using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class TransReqPatientDepositSDO
    {
        public string TransReqCode { get; set; }
        public decimal? Amount { get; set; }
        public string QrCode { get; set; }
    }
}
