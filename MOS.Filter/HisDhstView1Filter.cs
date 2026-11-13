using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.Filter
{
    public class HisDhstView1Filter: FilterBase
    {
        public enum RecordTypeBelong
        {
            CARE,
            TRACKING,
            EXAM
        }

        public long? TREATMENT_ID { get; set; }
        public long? TRACKING_ID { get; set; }
        public long? CARE_ID { get; set; }
        public long? DHST_SUM_ID { get; set; }
        public long? EXECUTE_ROOM_ID { get; set; }
        public long? EXECUTE_DEPARTMENT_ID { get; set; }
        public long? VACCINATION_EXAM_ID { get; set; }
        public List<long> CARE_IDs { get; set; }
        public List<long> VACCINATION_EXAM_IDs { get; set; }
        public List<long> TRACKING_IDs { get; set; }
        public List<long> TREATMENT_IDs { get; set; }
        public List<long> DHST_SUM_IDs { get; set; }
        public List<long> EXECUTE_ROOM_IDs { get; set; }
        public List<long> EXECUTE_DEPARTMENT_IDs { get; set; }

        public long? EXECUTE_TIME_FROM { get; set; }
        public long? EXECUTE_TIME_TO { get; set; }

        public bool? HAS_CARE_ID { get; set; }
        public bool? HAS_TRACKING_ID { get; set; }
        public bool? HAS_CARE_OR_TRACKING_ID { get; set; }
        public bool? HAS_HEIGHT_OR_WEIGHT { get; set; }
        public long? PATIENT_ID { get; set; } 

        public List<RecordTypeBelong> RECORD_TYPE_BELONGs { get; set; }

        public HisDhstView1Filter()
            : base()
        {
        }
    }
}
