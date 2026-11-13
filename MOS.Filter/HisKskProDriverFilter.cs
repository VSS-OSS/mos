
using System.Collections.Generic;

namespace MOS.Filter
{
    public class HisKskProDriverFilter : FilterBase
    {
        public long? SERVICE_REQ_ID { get; set; }
        public List<long> SERVICE_REQ_IDs { get; set; }
        public long? TDL_TREATMENT_ID { get; set; }
        public List<long> TDL_TREATMENT_IDs { get; set; }
        /// <summary>So giay (KSK_PRO_DRIVER_CODE) - so khop chinh xac.</summary>
        public string KSK_PRO_DRIVER_CODE { get; set; }

        public HisKskProDriverFilter()
            : base()
        {
        }
    }
}
