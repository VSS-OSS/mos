
namespace MOS.Filter
{
    public class HisPatientBankAccountViewFilter : FilterBase
    {
        public long? PATIENT_ID { get; set; }
        public long? PAYEE_BANK_ID { get; set; }
        public HisPatientBankAccountViewFilter()
            : base()
        {
        }
    }
}
