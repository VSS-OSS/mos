using System.Collections.Generic;
namespace MOS.Filter
{
    public class HisServiceSpecialityFilter : FilterBase
    {
        public long? SPECIALITY_ID { get; set; }
        public List<long> SPECIALITY_IDs { get; set; }
        public long? SERVICE_ID { get; set; }
        public List<long> SERVICE_IDs { get; set; }
        public HisServiceSpecialityFilter()
            : base()
        {
        }
    }
}
