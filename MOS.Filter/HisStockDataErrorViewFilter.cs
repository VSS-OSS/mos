
namespace MOS.Filter
{
    public class HisStockDataErrorViewFilter : FilterBase
    {
        public bool? GET_LASTEST_DATE { get; set; }
        public bool? IS_PROCESSED { get; set; }
        public string KEY_WORD { get; set; }
        public long? CREATE_DATE { get; set; }
        public HisStockDataErrorViewFilter()
            : base()
        {
        }
    }
}
