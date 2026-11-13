using System.Collections.Generic;

namespace MOS.Filter
{
    public class HisServiceFollowViewFilter : FilterBase
    {
        public long? SERVICE_ID { get; set; }
        public List<long> SERVICE_IDs { get; set; }
        public bool? IS_NOT_AUTO_ASSIGN { get; set; }

        public HisServiceFollowViewFilter()
            : base()
        {
        }
    }
}
