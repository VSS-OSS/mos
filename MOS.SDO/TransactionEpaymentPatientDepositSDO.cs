using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class TransactionEpaymentPatientDepositSDO
    {
        /// <summary>
        /// 
        /// </summary>
        public string CosServiceCode { get; set; }
        public long TreatmentId { get; set; }
        public long CashierRoomId { get; set; }
    }
}
