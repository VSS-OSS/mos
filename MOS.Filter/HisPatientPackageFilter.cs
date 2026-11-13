
using System.Collections.Generic;
namespace MOS.Filter
{
    public class HisPatientPackageFilter : FilterBase
    {
        public long? PATIENT_ID { get; set; }
        public List<long> PATIENT_IDs { get; set; }

        public HisPatientPackageFilter()
            : base()
        {
        }
    }
}
