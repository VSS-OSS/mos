
using System.Collections.Generic;
namespace MOS.Filter
{
    public class HisServiceExclusiveViewFilter : FilterBase
    {
        public long? SERVICE_ID { get; set; }
        public long? EXCLUSIVE_ID { get; set; }
        public long? SERVICE_ID__OR__EXCLUSIVE_ID { get; set; }
        public List<long> SERVICE_ID__OR__EXCLUSIVE_IDs { get; set; }
        public List<long> SERVICE_IDs { get; set; }
        public List<long> EXCLUSIVE_IDs { get; set; }
        public short? HANDLE_TYPE_ID { get; set; }
        public List<short> HANDLE_TYPE_IDs { get; set; }

        public HisServiceExclusiveViewFilter()
            : base()
        {
        }
    }
}
