using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class HisExpMestMedicineIsUsedSDO
    {
        public long ExpMestMedicineId { get; set; }
        public long? PhaseIsUsed { get; set; }
        public long? UsedTime {get; set;}
    }
}
