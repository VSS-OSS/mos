using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class PatientDepositSDO
    {
        public long TreatmentId { get; set; }
        public string CashierRoomCode { get; set; }
        public string Bank { get; set; }
        public string BankConfig { get; set; }
    }
}
