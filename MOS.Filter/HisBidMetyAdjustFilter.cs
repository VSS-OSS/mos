
namespace MOS.Filter
{
    public class HisBidMetyAdjustFilter : FilterBase
    {
        public long? SUPPLIER_ID { get; set; }
        public long? BID_MEDICINE_TYPE_ID { get; set; }
        public long? TDL_BID_ID { get; set; }

        public HisBidMetyAdjustFilter()
            : base()
        {
        }
    }
}
