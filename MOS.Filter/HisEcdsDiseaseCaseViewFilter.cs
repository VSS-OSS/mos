using System.Collections.Generic;

namespace MOS.Filter
{
    public class HisEcdsDiseaseCaseViewFilter : FilterBase
    {
        public HisEcdsDiseaseCaseViewFilter()
            : base()
        {
        }

        /// <summary>Loc theo ma ho so dieu tri (1 ca).</summary>
        public string TREATMENT_CODE { get; set; }

        /// <summary>Loc theo nhieu ma ho so dieu tri (batch).</summary>
        public List<string> TREATMENT_CODES { get; set; }
    }
}
