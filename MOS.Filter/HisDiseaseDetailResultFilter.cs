using System.Collections.Generic;

namespace MOS.Filter
{
    public class HisDiseaseDetailResultFilter : FilterBase
    {
        public long? KSK_GENERAL_ID { get; set; }

        public List<long> KSK_GENERAL_IDs { get; set; }

        public HisDiseaseDetailResultFilter()
            : base()
        {
        }
    }
}
