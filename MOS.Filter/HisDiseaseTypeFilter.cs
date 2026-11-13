
namespace MOS.Filter
{
    public class HisDiseaseTypeFilter : FilterBase
    {
        public long? IS_KSK_OVER_EIGHTEEN { get; set; }
        public long? IS_KSK_PERIOD_DRIVER { get; set; }
        public HisDiseaseTypeFilter()
            : base()
        {
        }
    }
}
