using System.Collections.Generic;

namespace MOS.Filter
{
    public class HisExpMedimateUsedFilter : FilterBase
    {
        public long? EXP_MEST_MATERIAL_ID { set; get; }
        public long? EXP_MEST_MEDICINE_ID { set; get; }
        public List<long> EXP_MEST_MEDICINE_IDs { set; get; }
        public long? TDL_TREATMENT_ID { set; get; }
        public long? MEDICATION_SESSION { set; get; } 
        public HisExpMedimateUsedFilter()
            : base()
        {
        }
    }
}
