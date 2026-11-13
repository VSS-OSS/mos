using System.Collections.Generic;
namespace MOS.Filter
{
    public class HisDepaPatientTypeFilter : FilterBase
    {
        public long? PATIENT_TYPE_ID { get; set; }
        public List<long> PATIENT_TYPE_IDs { get; set; }
        public long? DEPARTMENT_ID { get; set; }
        public List<long> DEPARTMENT_IDs { get; set; }
        public long? SERVICE_ID { get; set; }
        public List<long> SERVICE_IDs { get; set; }
        public HisDepaPatientTypeFilter()
            : base()
        {
        }
    }
}
