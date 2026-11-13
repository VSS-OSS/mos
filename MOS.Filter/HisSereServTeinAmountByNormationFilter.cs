using System.Collections.Generic;

namespace MOS.Filter
{
    public class HisSereServTeinAmountByNormationFilter
    {
        public long? EXECUTE_ROOM_ID { get; set; }
        public long? FINISH_TIME_FROM { get; set; }
        public long? FINISH_TIME_TO { get; set; }

        /// <summary>
        /// Lay ca y lenh chua hoan thanh (bo dieu kien SERVICE_REQ_STT_ID = HT)
        /// Khong truyen hoac khac true: giu nguyen hanh vi cu
        /// </summary>
        public bool? IS_INCLUDE_UNFINISHED { get; set; }

        /// <summary>
        /// Lay ca y lenh da gan phieu xuat truoc do (bo dieu kien EXP_MEST_ID IS NULL)
        /// Khong truyen hoac khac true: giu nguyen hanh vi cu
        /// </summary>
        public bool? IS_INCLUDE_EXPORTED { get; set; }

        public HisSereServTeinAmountByNormationFilter()
            : base()
        {
        }
    }
}
