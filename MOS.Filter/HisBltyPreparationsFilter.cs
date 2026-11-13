
using System.Collections.Generic;
namespace MOS.Filter
{
    public class HisBltyPreparationsFilter : FilterBase
    {
        public long? PREPARATIONS_BLOOD_ID { get; set; }
        public List<long> PREPARATIONS_BLOOD_IDs { get; set; }

        public HisBltyPreparationsFilter()
            : base()
        {
        }
    }
}
