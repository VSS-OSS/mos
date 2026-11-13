
using System.Collections.Generic;
namespace MOS.Filter
{
    public class HisSereServViexFilter : FilterBase
    {
        public long? TDL_TREATMENT_ID { get; set; }
        public long? SERE_SERV_ID { get; set; }
        public List<long> SERE_SERV_IDs { get; set; }

        public HisSereServViexFilter()
            : base()
        {
        }
    }
}
