using System.Collections.Generic;

namespace MOS.Filter
{
    public class HisFundAllocationDtFilter : FilterBase
    {
        public long? FUND_ALLOCATION_ID { get; set; }
        public List<long> FUND_ALLOCATION_IDs { get; set; }
        public long? SERE_SERV_ID { get; set; }
        public List<long> SERE_SERV_IDs { get; set; }

        public HisFundAllocationDtFilter()
            : base()
        {
        }
    }
}
