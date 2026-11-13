using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    /// <summary>
    /// Du lieu dau vao chuc nang day lai dong bo CSDL 4750 thu cong
    /// </summary>
    public class HisTreatmentSyncCsdl4750SDO
    {
        /// <summary>
        /// Danh sach id ho so dieu tri can day lai
        /// </summary>
        public List<long> TreatmentIds { get; set; }

        /// <summary>
        /// Loai su kien can day lai: 1 = Check-in, 2 = Bat dau kham, 3 = Ket thuc dieu tri
        /// De null = day lai tat ca su kien dang loi cua ho so
        /// </summary>
        public long? EventType { get; set; }
    }

    /// <summary>
    /// Trang thai dong bo CSDL 4750 tra ve sau khi day lai
    /// </summary>
    public class HisTreatmentCsdl4750StatusSDO
    {
        public long TreatmentId { get; set; }
        public string TreatmentCode { get; set; }

        public short? CheckInResult { get; set; }
        public string CheckInDesc { get; set; }
        public long? CheckInTime { get; set; }

        public short? ExamResult { get; set; }
        public string ExamDesc { get; set; }
        public long? ExamTime { get; set; }

        public short? FinishResult { get; set; }
        public string FinishDesc { get; set; }
        public long? FinishTime { get; set; }
        public string FinishUrl { get; set; }
    }
}
