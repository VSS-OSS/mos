
using System.Collections.Generic;

namespace MOS.Filter
{
    public class HisKskSyncViewFilter : FilterBase
    {
        public HisKskSyncViewFilter()
            : base()
        {
        }

        /// <summary>Ma dieu tri (loc chinh xac)</summary>
        public string TREATMENT_CODE__EXACT { get; set; }

        /// <summary>
        /// Danh sach ma dieu tri (loc chinh xac, nhieu ma trong MOT luot goi).
        ///
        /// Dung cho nut "NK dieu kien loc" o man Dong bo kham suc khoe: nguoi dung nhap tep Excel
        /// hang tram ma dieu tri. Neu chi co TREATMENT_CODE__EXACT thi may tram phai goi hang tram
        /// luot, rat cham.
        ///
        /// LUU Y GIOI HAN CUA ORACLE: menh de IN chi nhan toi da 1000 phan tu, nen ben goi phai
        /// chia lo truoc khi truyen (man hinh dang chia 500 ma moi lo).
        /// </summary>
        public List<string> TREATMENT_CODES { get; set; }

        /// <summary>Ma benh nhan (loc chinh xac)</summary>
        public string PATIENT_CODE__EXACT { get; set; }

        /// <summary>Loai KSK (rong = tat ca)</summary>
        public long? KSK_TYPE_ID { get; set; }

        /// <summary>Ngay ket luan tu (yyyyMMddHHmmss)</summary>
        public long? CONCLUSION_TIME_FROM { get; set; }

        /// <summary>Ngay ket luan den (yyyyMMddHHmmss)</summary>
        public long? CONCLUSION_TIME_TO { get; set; }

        /// <summary>Trang thai day (rong = tat ca). 0=Chua dong bo, 1=Da dong bo, 2=That bai</summary>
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
