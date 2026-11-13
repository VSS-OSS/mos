
namespace MOS.Filter
{
    public class HisHolidayPoliciesFilter : FilterBase
    {
        public long? DAY_OF_WEEK { get; set; }
        public long? DAY_OF_YEAR { get; set; }
        public long? HOLIDAY { get; set; }
        public long? HOLIDAY_POLICIES_TYPE { get; set; }
        public long? PATIENT_TYPE_ID { get; set; }
        public string HOLIDAY_POLICIES_CODE { get; set; }
        public bool IS_WARNING_DEPOSIT_SERVICE { get; set; }
        public HisHolidayPoliciesFilter()
            : base()
        {
        }
    }
}
