
namespace MOS.Filter
{
    public class HisBidMetyAdjustViewFilter : FilterBase
    {
        public long? SUPPLIER_ID { get; set; }
        public long? BID_MEDICINE_TYPE_ID { get; set; }
        public long? TDL_BID_ID { get; set; }

        public HisBidMetyAdjustViewFilter()
            : base()
        {
        }
    }
}
