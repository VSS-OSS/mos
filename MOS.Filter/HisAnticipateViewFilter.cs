
using System.Collections.Generic;
namespace MOS.Filter
{
    public class HisAnticipateViewFilter : FilterBase
    {
        /// <summary>
        /// true: chi phieu du tru cung ung (SUPPLY_STT co gia tri); false: chi phieu du tru cu
        /// </summary>
        public bool? IS_SUPPLY { get; set; }
        public short? SUPPLY_STT { get; set; }
        public List<short> SUPPLY_STTs { get; set; }
        public long? RECEIVE_MEDI_STOCK_ID { get; set; }
        public List<long> RECEIVE_MEDI_STOCK_IDs { get; set; }
        /// <summary>
        /// Ky du tru tu / den (yyyyMM01000000)
        /// </summary>
        public long? SUPPLY_PERIOD_FROM { get; set; }
        public long? SUPPLY_PERIOD_TO { get; set; }
        public long? SUPPLY_APPROVE_TIME_FROM { get; set; }
        public long? SUPPLY_APPROVE_TIME_TO { get; set; }

        public HisAnticipateViewFilter()
            : base()
        {
        }
    }
}
