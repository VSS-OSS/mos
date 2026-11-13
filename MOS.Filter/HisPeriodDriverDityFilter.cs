
using System.Collections.Generic;

namespace MOS.Filter
{
    public class HisPeriodDriverDityFilter : FilterBase
    {
        public long? KSK_PERIOD_DRIVER_ID { get; set; }
        public List<long> KSK_PERIOD_DRIVER_IDs { get; set; }
        public long? KSK_OVER_EIGHTEEN_ID { get; set; }
        public List<long> KSK_OVER_EIGHTEEN_IDs { get; set; }
        /// <summary>Giay KSK dinh ky nguoi hanh nghe lai xe o to - Mau 06 TT 25/2026 (HIS_KSK_PRO_DRIVER).</summary>
        public long? KSK_PRO_DRIVER_ID { get; set; }
        public List<long> KSK_PRO_DRIVER_IDs { get; set; }

        public HisPeriodDriverDityFilter()
            : base()
        {
        }
    }
}
