
using System.Collections.Generic;
namespace MOS.Filter
{
    public class HisAntibioticNewRegViewFilter : FilterBase
    {
        public long? ANTIBIOTIC_REQUEST_ID { get; set; }
        public List<long> ANTIBIOTIC_REQUEST_IDs { get; set; }
        public long? TREATMENT_ID { get; set; }
        public List<long> TREATMENT_IDs { get; set; }
        public long? START_DATE_FROM { get; set; }
        public long? START_DATE_TO { get; set; }
        public long? END_DATE_FROM { get; set; }
        public long? END_DATE_TO { get; set; }
        public short? IS_APPROVAL_REQUIRED { get; set; }
        public bool? IS_ANTIBIOTIC_REQUEST_STT_REQ_APP { get; set; } //true ANTIBIOTIC_REQUEST_STT = 1 hoặc 2 trang thai yc hoac phe duyet
        public HisAntibioticNewRegViewFilter()
            : base()
        {
        }
    }
}
