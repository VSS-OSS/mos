
namespace MOS.Filter
{
    public class HisBidMatyAdjustViewFilter : FilterBase
    {
        public long? SUPPLIER_ID { get; set; }
        public long? BID_MATERIAL_TYPE_ID { get; set; }
        public long? TDL_BID_ID { get; set; }

        public HisBidMatyAdjustViewFilter()
            : base()
        {
        }
    }
}
