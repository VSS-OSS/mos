using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class HisExpMestUsedResultSDO
    {
        public List<HIS_EXP_MEST_MEDICINE> ExpMedicines { get; set; }
        public List<HIS_EXP_MEST_MATERIAL> ExpMaterials { get; set; }
    }
}
