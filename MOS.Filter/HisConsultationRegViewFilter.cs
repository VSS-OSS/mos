
using System.Collections.Generic;
namespace MOS.Filter
{
    public class HisConsultationRegViewFilter : FilterBase
    {
        public string CONSULTATION_REG_CODE { get; set; }
        public long? REGISTER_DATE_FROM { get; set; }
        public long? REGISTER_DATE_TO { get; set; }
        public long? EXECUTE_DATE_FROM { get; set; }
        public long? EXECUTE_DATE_TO { get; set; }
        public long? REGISTER_STT_ID { get; set; }
        public List<long> REGISTER_STT_IDs { get; set; }
        public string EXECUTE_LOGINNAME { get; set; }
        public long? PATIENT_ID { get; set; }
        public string PATIENT_CODE { get; set; }
        public string PERSON_CODE { get; set; }
        public string MOBILE { get; set; }
        public string CMND_OR_CCCD { get; set; }
        public long? BRANCH_ID { get; set; }

        public HisConsultationRegViewFilter()
            : base()
        {
        }
    }
}
