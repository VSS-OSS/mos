
namespace MOS.Filter
{
    public class HisExamServiceTempFilter : FilterBase
    {
        public string KEY_WORD__CODE__NAME { get; set; }
        public short? IS_PUBLIC { get; set; }
        public long? PUBLIC_DEPARTMENT_ID { get; set; }

        public HisExamServiceTempFilter()
            : base()
        {
        }
    }
}
