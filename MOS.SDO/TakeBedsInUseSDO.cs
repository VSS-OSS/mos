using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class TakeBedsInUseSDO
    {
        public List<long> BedIds { get; set; }
        public long StartTime { get; set; }
        public long? FinishTime { get; set; }
    }
}
