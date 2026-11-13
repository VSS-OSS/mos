
namespace MOS.Filter
{
    public class HisPatientBankAccountFilter : FilterBase
    {
        public long? PATIENT_ID { get; set; }
        public long? PAYEE_BANK_ID { get; set; }
        public HisPatientBankAccountFilter()
            : base()
        {
        }
    }
}
