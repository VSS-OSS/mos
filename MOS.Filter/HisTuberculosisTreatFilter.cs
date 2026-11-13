
using System.Collections.Generic;
namespace MOS.Filter
{
    public class HisTuberculosisTreatFilter : FilterBase
    {
        public long? TREATMENT_ID { get; set; }
        public List<long> TREATMENT_IDs { get; set; }
        public HisTuberculosisTreatFilter()
            : base()
        {
        }
    }
}
