
namespace MOS.Filter
{
    public class HisPatientPackageViewFilter : FilterBase
    {
        public HisPatientPackageViewFilter()
            : base()
        {
        }

        public string PATIENT_CODE { get; set; }

        public string PATIENT_NAME { get; set; }
    }
}
