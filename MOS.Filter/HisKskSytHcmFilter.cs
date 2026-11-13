
using System.Collections.Generic;

namespace MOS.Filter
{
    public class HisKskSytHcmFilter : FilterBase
    {
        public long? KSK_OVER_EIGHTEEN_ID { get; set; }
        public List<long> KSK_OVER_EIGHTEEN_IDs { get; set; }

        public HisKskSytHcmFilter()
            : base()
        {
        }
    }
}
