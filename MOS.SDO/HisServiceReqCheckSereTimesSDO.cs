using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class HisServiceReqCheckSereTimesSDO
    {
        public long TreatmentId { get; set; }
        public List<string> Loginnames { get; set; }
        public List<long> SereTimes { get; set; }
    }
}
