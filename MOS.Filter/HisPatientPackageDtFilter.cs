using System.Collections.Generic;

namespace MOS.Filter
{
    public class HisPatientPackageDtFilter : FilterBase
    {
        public long? PATIENT_PACKAGE_ID { get; set; }
        public List<long> PATIENT_PACKAGE_IDs { get; set; }

        public HisPatientPackageDtFilter()
            : base()
        {
        }
    }
}
