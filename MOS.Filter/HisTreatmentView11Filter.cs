using System.Collections.Generic;

namespace MOS.Filter
{
    public class HisTreatmentView11Filter : FilterBase
    {
        public string PATIENT_CODE__EXACT { get; set; }
        public string TREATMENT_CODE__EXACT { get; set; }
        public string MR_STORE_CODE__EXACT { get; set; }
        public long? STORE_DATE_FROM { get; set; }
        public long? STORE_DATE_TO { get; set; }
        public long? IN_DATE_FROM { get; set; }
        public long? IN_DATE_TO { get; set; }
        public long? OUT_DATE_FROM { get; set; }
        public long? OUT_DATE_TO { get; set; }
        public long? LAST_DEPARTMENT_ID { get; set; }
        public long? END_DEPARTMENT_ID { get; set; }
        public long? RECORD_INSPECTION_STT_ID { get; set; }
        public bool? IS_PAUSE { get; set; }
        public bool? HAS_MEDI_RECORD { get; set; }
        public bool? HAS_RECORD_INSPECTION_STT_ID { get; set; }
        public long? BRANCH_ID { get; set; }

        public string PATIENT_NAME { get; set; }
        public long? DEATH_TIME_FROM { get; set; }
        public long? DEATH_TIME_TO { get; set; }
        public long? DEATH_ISSUED_DATE_FROM { get; set; }
        public long? DEATH_ISSUED_DATE_TO { get; set; }
        public long? DEATH_SYNC_RESULT_TYPE { get; set; }
        public List<long> END_DEPARTMENT_IDs { get; set; }
        public long? TREATMENT_END_TYPE_ID { get; set; }
        public long? TREATMENT_RESULT_ID { get; set; }
        public long? DEATH_CASE_SYNC_RESULT { get; set; }
        public List<long> TREATMENT_END_TYPE_IDs { get; set; }

        /// <summary>
        /// Gioi han ket qua theo viec ho so co thuoc danh sach da tiep nhan giam dinh hay khong
        /// (true: da co ban ghi HIS_RECORD_INSPECTION_IMP; false: chua tung duoc tiep nhan)
        /// </summary>
        public bool? HAS_RECORD_INSPECTION_IMP { get; set; }
        /// <summary>
        /// Thoi diem nhap khau (tu), dinh dang yyyyMMddHHmmss
        /// </summary>
        public long? IMPORT_TIME_FROM { get; set; }
        /// <summary>
        /// Thoi diem nhap khau (den), dinh dang yyyyMMddHHmmss
        /// </summary>
        public long? IMPORT_TIME_TO { get; set; }
        /// <summary>
        /// Danh sach ma dieu tri can tra cuu (dung khi kiem tra du lieu file nhap khau theo lo)
        /// </summary>
        public List<string> TREATMENT_CODEs { get; set; }

        public HisTreatmentView11Filter()
            : base()
        {
        }
    }
}
