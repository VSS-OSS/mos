using System.Collections.Generic;

namespace MOS.Filter
{
    public class HisFundAllocationFilter : FilterBase
    {
        public long? TREATMENT_ID { get; set; }
        public List<long> TREATMENT_IDs { get; set; }
        public long? FUND_ID { get; set; }
        /// <summary>
        /// true: da chot (IS_FINISH = 1), false: chua chot
        /// </summary>
        public bool? IS_FINISH { get; set; }
        /// <summary>
        /// true: da huy (IS_CANCEL = 1), false: chua huy
        /// </summary>
        public bool? IS_CANCEL { get; set; }

        public HisFundAllocationFilter()
            : base()
        {
        }
    }
}
