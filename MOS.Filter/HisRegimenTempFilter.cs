
using System.Collections.Generic;
namespace MOS.Filter
{
    public class HisRegimenTempFilter : FilterBase
    {
        public long? DEPARTMENT_ID { get; set; }
        public List<long> DEPARTMENT_IDs { get; set; }
        public bool? IS_PUBLIC { get; set; }
        public bool? IS_PUBLIC_IN_DEPARTMENT { get; set; }

        public HisRegimenTempFilter()
            : base()
        {
        }
    }
}
