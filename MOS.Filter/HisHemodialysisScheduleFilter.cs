
using System.Collections.Generic;

namespace MOS.Filter
{
    public class HisHemodialysisScheduleFilter : FilterBase
    {
        public HisHemodialysisScheduleFilter()
            : base()
        {
        }

        //Loc theo ca chay than
        public long? KIDNEY_SHIFT { get; set; }
        public List<long> KIDNEY_SHIFTs { get; set; }

        //Loc theo phong
        public long? ROOM_ID { get; set; }
        public List<long> ROOM_IDs { get; set; }

        //Loc theo ngay chay (8 so YYYYMMDD)
        public long? SCHEDULE_DATE { get; set; }
        public List<long> SCHEDULE_DATEs { get; set; }
    }
}
