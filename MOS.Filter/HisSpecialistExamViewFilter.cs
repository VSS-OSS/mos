
namespace MOS.Filter
{
    public class HisSpecialistExamViewFilter : FilterBase
    {
        public long? INVITE_TIME_FROM { get; set; }
        public long? INVITE_TIME_TO { get; set; }
        public long? INVITE_DEPARMENT_ID { get; set; }
        public long? EXAM_EXECUTE_DEPARMENT_ID { get; set; }
        public long? IS_APPROVAL { get; set; } //0 - chua duyet (IS_APPROVAL = null ), 1 - da duyet (IS_APPROVAL = 1), 2 - tu choi (IS_APPROVAL = 2)
        public string TREATMENT_CODE { get; set; }
        public string PATIENT_CODE { get; set; }
        public short? INVITE_TYPE { get; set; }
        /// <summary>Muc do: 1 - Thuong (bao gom ca chua chon), 2 - Khan. Null - Tat ca</summary>
        public short? URGENCY_LEVEL { get; set; }

        public HisSpecialistExamViewFilter()
            : base()
        {
        }
    }
}
