using System;

namespace MOS.SDO
{
    /// <summary>
    /// Benh nhan dang giu giuong: con nam buong (chua roi buong), chua chuyen khoa, chua ra vien.
    /// Giuong dang giu la giuong cua ban ghi nam giuong gan nhat trong lan vao buong do.
    /// </summary>
    public class HisBedHeldSDO
    {
        public long BedId { get; set; }
        public long BedLogId { get; set; }
        public long TreatmentBedRoomId { get; set; }
        public long TreatmentId { get; set; }
        public string TreatmentCode { get; set; }
        public string PatientName { get; set; }
        /// <summary>
        /// START_TIME cua ban ghi nam giuong gan nhat
        /// </summary>
        public long StartTime { get; set; }
        /// <summary>
        /// FINISH_TIME cua ban ghi nam giuong gan nhat (co the rong)
        /// </summary>
        public long? FinishTime { get; set; }
    }
}
