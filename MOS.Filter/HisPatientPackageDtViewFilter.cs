using System.Collections.Generic;

namespace MOS.Filter
{
    public class HisPatientPackageDtViewFilter : FilterBase
    {
        public long? PATIENT_PACKAGE_ID { get; set; }
        public List<long> PATIENT_PACKAGE_IDs { get; set; }

        public HisPatientPackageDtViewFilter()
            : base()
        {
        }
    }
}
