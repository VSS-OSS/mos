
using System.Collections.Generic;
namespace MOS.Filter
{
    public class HisSurgQuotaViewFilter : FilterBase
    {
        public long? SERVICE_TYPE_ID { get; set; }
        public long? PTTT_GROUP_ID { get; set; }
        public string SPECIALITY_KEY { get; set; }
        public List<long> SERVICE_TYPE_IDs { get; set; }
        public List<long> PTTT_GROUP_IDs { get; set; }
        public string HEIN_SERVICE_BHYT_CODE { get; set; }
        public HisSurgQuotaViewFilter()
            : base()
        {
        }
    }
}
