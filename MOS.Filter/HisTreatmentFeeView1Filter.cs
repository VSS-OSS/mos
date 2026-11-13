
using System.Collections.Generic;
namespace MOS.Filter
{
    public class HisTreatmentFeeView1Filter : FilterBase
    {
        public bool? IS_PAUSE { get; set; }
        public long? PATIENT_ID { get; set; }
        public short? IS_LOCK_HEIN { get; set; }
        public string VIR_PATIENT_NAME { get; set; }
        public string PATIENT_CODE { get; set; }
        public string TREATMENT_CODE { get; set; }
        public List<long> PATIENT_IDs { get; set; }
        public List<long> TDL_PATIENT_TYPE_IDs { get; set; }
        public List<long> TDL_TREATMENT_TYPE_IDs { get; set; }
        public bool? IS_GUARANTEE { get; set; }
        public long? BRANCH_ID { get; set; }
        public List<long> END_ROOM_IDs { get; set; }
        public long? FEE_LOCK_TIME_FROM { get; set; }
        public long? FEE_LOCK_TIME_TO { get; set; }
        public long? HOSPITALIZE_DEPARTMENT_ID { get; set; }
        public long? IN_DATE_EQUAL { get; set; }
        public long? IN_MONTH_EQUAL { get; set; }
        public long? IN_YEAR_EQUAL { get; set; }
        public long? IN_TIME_FROM { get; set; }
        public long? IN_TIME_TO { get; set; }
        public long? OUT_DATE_EQUAL { get; set; }
        public long? OUT_MONTH_EQUAL { get; set; }
        public long? OUT_YEAR_EQUAL { get; set; }
        public long? OUT_TIME_FROM { get; set; }
        public long? OUT_TIME_TO { get; set; }
        public HisTreatmentFeeView1Filter()
            : base()
        {
        }
    }
}
