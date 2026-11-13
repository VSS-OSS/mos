using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class HisExpMestUsedSDO
    {
        public List<long> ExpMedicineIds { get; set; }
        public List<long> ExpMaterialIds { get; set; }
        public long? UsedTime { get; set; }
    }
}
