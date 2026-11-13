using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class HisServiceReqCheckAssignSimultaneitySDO
    {
        public long? TreatmentId { get; set; }
        public List<HisServiceReqCheckAssignSimultaneityCheckInfosSDO> CheckInfos { get; set; }
    }

    public class HisServiceReqCheckAssignSimultaneityCheckInfosSDO
    {
        public string LoginName { get; set; }
        public List<long> CheckTimes { get; set; }
    }
}
