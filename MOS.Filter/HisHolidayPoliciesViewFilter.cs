
namespace MOS.Filter
{
    public class HisHolidayPoliciesViewFilter : FilterBase
    {
        public long? PATIENT_TYPE_ID { get; set; }
        public string PATIENT_TYPE_CODE { get; set; }

        public bool IS_WARNING_DEPOSIT_SERVICE { get; set; }
        public HisHolidayPoliciesViewFilter()
            : base()
        {
        }
    }
}
