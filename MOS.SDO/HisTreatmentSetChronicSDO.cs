using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    /// <summary>
    /// Du lieu danh dau/bo danh dau "man tinh" cho dot dieu tri ngay tai man ket thuc dieu tri.
    /// </summary>
    public class HisTreatmentSetChronicSDO
    {
        /// <summary>
        /// Id ho so dieu tri
        /// </summary>
        public long TreatmentId { get; set; }

        /// <summary>
        /// true: danh dau man tinh; false: thu hoi danh dau man tinh
        /// </summary>
        public bool IsChronic { get; set; }

        /// <summary>
        /// Phong thuc hien yeu cau
        /// </summary>
        public long RequestRoomId { get; set; }

        /// <summary>
        /// Thoi diem cua dong dien dieu tri "Dieu tri ngoai tru" (yyyyMMddHHmmss).
        ///
        /// Frontend gui gia tri o "Thoi gian ra" tren form. BAT BUOC phai &lt;= thoi gian ket thuc
        /// dieu tri, vi HisTreatmentUtil.SetTdl gan
        /// HIS_TREATMENT.CLINICAL_IN_TIME = LOG_TIME cua dong dien dieu tri dau tien,
        /// va HisTreatmentFinishCheck.IsValidOutTime chan neu CLINICAL_IN_TIME &gt; OUT_TIME
        /// (loi "Thoi gian ra vien khong duoc nho hon thoi gian nhap vien").
        ///
        /// De trong / &lt;= 0 --> lay thoi diem he thong.
        /// </summary>
        public Nullable<long> LogTime { get; set; }
    }
}
