using System.Collections.Generic;

namespace MOS.Filter
{
    public class HisFundAllocationViewFilter : FilterBase
    {
        public long? TREATMENT_ID { get; set; }
        public List<long> TREATMENT_IDs { get; set; }
        public long? FUND_ID { get; set; }
        /// <summary>
        /// true: chi lay phien ban hien hanh cua ho so (IS_CURRENT = 1)
        /// </summary>
        public bool? IS_CURRENT { get; set; }
        /// <summary>
        /// true: da chot (IS_FINISH = 1), false: chua chot
        /// </summary>
        public bool? IS_FINISH { get; set; }
        /// <summary>
        /// true: chi phi ho so da thay doi so voi phan bo (IS_COST_CHANGED = 1)
        /// </summary>
        public bool? IS_COST_CHANGED { get; set; }

        public HisFundAllocationViewFilter()
            : base()
        {
        }
    }
}
