
namespace MOS.Filter
{
    public class HisBidViewFilter : FilterBase
    {
        public long? SUPPLIER_ID { get; set; }
        public long? VALID_TIME { get; set; }
         
        public HisBidViewFilter()
            : base()
        {
        }
    }
}
