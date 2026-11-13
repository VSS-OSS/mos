
namespace MOS.Filter
{
    public class HisAncillaryServPatyViewFilter : FilterBase
    {
        public long? SERVICE_ID { get; set; }
        public long? CHILD_SERVICE_ID { get; set; }
        public long? PATIENT_TYPE_ID { get; set; }

        public HisAncillaryServPatyViewFilter()
            : base()
        {
        }
    }
}
