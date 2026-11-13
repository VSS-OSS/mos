using System.Collections.Generic;

namespace MOS.Filter
{
    public class HisNumOrderBlockOccupiedStatusFilter
    {
        public long ROOM_ID { get; set; }
        public long ISSUE_DATE { get; set; }
        public long? NUM_ORDER_BLOCK_ID { get; set; }
        public string FROM_TIME__FROM { get; set; }
        public string TO_TIME__FROM { get; set; }
        /// <summary>
        /// Dinh danh nguoi goi, chi dung de tinh co IS_MINE (viec 54282). Khong loc du lieu.
        /// </summary>
        public string HOLD_OWNER { get; set; }

        public HisNumOrderBlockOccupiedStatusFilter()
            : base()
        {
        }
    }
}