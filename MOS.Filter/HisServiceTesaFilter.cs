
namespace MOS.Filter
{
    public class HisServiceTesaFilter : FilterBase
    {
        public long? SERVICE_ID { get; set; }
        public long? TEST_SAME_TYPE_ID { get; set; }

        public HisServiceTesaFilter()
            : base()
        {
        }
    }
}
