
using System.Collections.Generic;

namespace MOS.Filter
{
    public class HisKskSytHcmM2Filter : FilterBase
    {
        public long? KSK_UNDER_EIGHTEEN_ID { get; set; }
        public List<long> KSK_UNDER_EIGHTEEN_IDs { get; set; }

        public HisKskSytHcmM2Filter()
            : base()
        {
        }
    }
}
