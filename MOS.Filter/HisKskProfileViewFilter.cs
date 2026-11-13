
namespace MOS.Filter
{
    public class HisKskProfileViewFilter : FilterBase
    {
        public HisKskProfileViewFilter()
            : base()
        {
        }

        /// <summary>Ma dieu tri (loc chinh xac)</summary>
        public string TREATMENT_CODE__EXACT { get; set; }

        /// <summary>Ma benh nhan (loc chinh xac)</summary>
        public string PATIENT_CODE__EXACT { get; set; }

        /// <summary>Loai KSK (rong = tat ca)</summary>
        public long? KSK_TYPE_ID { get; set; }

        /// <summary>Ngay ket luan tu (yyyyMMddHHmmss)</summary>
        public long? CONCLUSION_TIME_FROM { get; set; }

        /// <summary>Ngay ket luan den (yyyyMMddHHmmss)</summary>
        public long? CONCLUSION_TIME_TO { get; set; }

        /// <summary>Trang thai day (rong = tat ca). 1=Chua dong bo, 2=Da dong bo, 3=That bai</summary>
        public long? SYNC_RESULT_TYPE { get; set; }

        /// <summary>Ngay vao vien tu (yyyyMMddHHmmss)</summary>
        public long? IN_TIME_FROM { get; set; }

        /// <summary>Ngay vao vien den (yyyyMMddHHmmss)</summary>
        public long? IN_TIME_TO { get; set; }

        /// <summary>Ngay ra vien tu (yyyyMMddHHmmss)</summary>
        public long? OUT_TIME_FROM { get; set; }

        /// <summary>Ngay ra vien den (yyyyMMddHHmmss)</summary>
        public long? OUT_TIME_TO { get; set; }

        /// <summary>Ngay khoa vien phi tu (yyyyMMddHHmmss)</summary>
        public long? FEE_LOCK_TIME_FROM { get; set; }

        /// <summary>Ngay khoa vien phi den (yyyyMMddHHmmss)</summary>
        public long? FEE_LOCK_TIME_TO { get; set; }

        // KEY_WORD (tu khoa: ma BN / ten BN / ma dieu tri / ma y lenh) ke thua tu FilterBase
    }
}
