using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class HisTreatmentUnfinishSDO
    {
        public long treatmentId { get; set; }
        public string Reason { get; set; }
    }

    public class HisTreatmentRequestUnfinishSDO
    {
        public long TreatmentID { get; set; }
        public string ReasonUnfinish { get; set; }
    }
}
