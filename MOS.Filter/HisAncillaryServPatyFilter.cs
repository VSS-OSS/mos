
using System.Collections.Generic;
namespace MOS.Filter
{
    public class HisAncillaryServPatyFilter : FilterBase
    {
        public long? SERVICE_ID { get; set; }
        public long? CHILD_SERVICE_ID { get; set; }
        public long? PATIENT_TYPE_ID { get; set; }
        public List<long> SERVICE_IDs { get; set; }

        public HisAncillaryServPatyFilter()
            : base()
        {
        }
    }
}
