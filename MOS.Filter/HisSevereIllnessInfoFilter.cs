
using System.Collections.Generic;
namespace MOS.Filter
{
    public class HisSevereIllnessInfoFilter : FilterBase
    {
        public long? TREATMENT_ID { get; set; }
        public bool? IS_DEATH { get; set; }
        public List<long> TREATMENT_IDs { get; set; }
        public bool? IS_DEATH_CASE_SYNC_RESULT_SUCCESS { get; set; }
        public HisSevereIllnessInfoFilter()
            : base()
        {
        }
    }
}
