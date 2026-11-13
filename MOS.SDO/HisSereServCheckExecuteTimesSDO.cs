using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class HisSereServCheckExecuteTimesSDO
    {
        public long TreatmentId { get; set; }
        public List<string> Loginnames { get; set; }
        public ExecuteTime ExecuteTime { get; set; }
    }

    public class ExecuteTime
    {
        public long BeginTime { get; set; }
        public long EndTime { get; set; }
    }
}
