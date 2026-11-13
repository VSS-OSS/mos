
namespace MOS.Filter
{
    public class HisDrugUseAnalysisFilter : FilterBase
    {
        public long? TRACKING_ID { get; set; }
        public long? TDL_TREATMENT_ID { get; set; }

        public HisDrugUseAnalysisFilter()
            : base()
        {
        }
    }
}
