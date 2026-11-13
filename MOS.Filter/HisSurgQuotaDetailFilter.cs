
using System.Collections.Generic;
namespace MOS.Filter
{
    public class HisSurgQuotaDetailFilter : FilterBase
    {
        public long? SURG_QUOTA_ID { get; set; }
        public long? EXECUTE_ROLE_ID { get; set; }
        public List<long> SURG_QUOTA_IDs { get; set; }
        public List<long> EXECUTE_ROLE_IDs { get; set; }

        public HisSurgQuotaDetailFilter()
            : base()
        {
        }
    }
}
