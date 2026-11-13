
using System.Collections.Generic;
namespace MOS.Filter
{
    public class HisTreatmentBedRoomView2Filter : FilterBase
    {
        public long? TREATMENT_ID { get; set; }
        public List<long> TREATMENT_IDs { get; set; }

        public long? BED_ROOM_ID { get; set; }
        public List<long> BED_ROOM_IDs { get; set; }

        public long? BED_ID { get; set; }
        public List<long> BED_IDs { get; set; }

        public long? DEPARTMENT_ID { get; set; }
        public List<long> DEPARTMENT_IDs { get; set; }

        public long? HOSPITALIZE_DEPARTMENT_ID { get; set; }

        public long? ADD_TIME_FROM { get; set; }
        public long? ADD_TIME_TO { get; set; }
        public long? REMOVE_TIME_FROM { get; set; }

        public long? IN_TIME_FROM { get; set; }
        public long? IN_TIME_TO { get; set; }

        /// <summary>
        /// true: dang trong buong (REMOVE_TIME is null), false: da ra khoi buong
        /// </summary>
        public bool? IS_IN_ROOM { get; set; }

        /// <summary>
        /// true: ho so tam dung (IS_PAUSE = 1), false: ho so dang dieu tri (IS_PAUSE null hoac khac 1)
        /// </summary>
        public bool? IS_PAUSE { get; set; }

        public bool? HAS_CO_TREATMENT_ID { get; set; }
        public bool? IS_APPROVE_FINISH { get; set; }

        public string TREATMENT_CODE__EXACT { get; set; }
        public string TDL_PATIENT_CODE__EXACT { get; set; }

        public string KEYWORD__PATIENT_NAME__TREATMENT_CODE__BED_NAME__PATIENT_CODE { get; set; }

        public HisTreatmentBedRoomView2Filter()
            : base()
        {
        }
    }
}
