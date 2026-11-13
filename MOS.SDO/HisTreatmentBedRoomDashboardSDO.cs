using System.Collections.Generic;

namespace MOS.SDO
{
    /// <summary>
    /// Dau vao API api/HisTreatmentBedRoom/Dashboard
    /// </summary>
    public class HisTreatmentBedRoomDashboardFilterSDO
    {
        /// <summary>
        /// Danh sach buong/phong benh can thong ke
        /// </summary>
        public List<long> BED_ROOM_IDs { get; set; }

        /// <summary>
        /// Khoa nguoi dung dang thuc hien (dung cho cac chi so Cho nhap vien, Nhap vien, Xuat vien)
        /// </summary>
        public long? DEPARTMENT_ID { get; set; }
    }

    public class HisTreatmentBedRoomDashboardSDO
    {
        public HisTreatmentBedRoomDashboardSDO()
        {
            this.CareLevels = new List<TreatmentBedRoomCareLevelSDO>();
            this.Rooms = new List<TreatmentBedRoomDashboardRoomSDO>();
        }

        /// <summary>
        /// Noi tru hien tai
        /// </summary>
        public long CurrentInpatientTotal { get; set; }

        /// <summary>
        /// Cho nhap vien
        /// </summary>
        public long WaitingHospitalizeTotal { get; set; }

        /// <summary>
        /// Nhap vien trong ngay
        /// </summary>
        public long HospitalizeTotal { get; set; }

        /// <summary>
        /// Xuat vien trong ngay
        /// </summary>
        public long DischargeTotal { get; set; }

        /// <summary>
        /// Tong so giuong benh
        /// </summary>
        public long BedTotal { get; set; }

        /// <summary>
        /// So giuong dang su dung (giuong nam ghep chi tinh 1)
        /// </summary>
        public long UsedBedTotal { get; set; }

        /// <summary>
        /// So giuong trong
        /// </summary>
        public long EmptyBedTotal { get; set; }

        /// <summary>
        /// Thong ke benh nhan theo che do cham soc
        /// </summary>
        public List<TreatmentBedRoomCareLevelSDO> CareLevels { get; set; }

        /// <summary>
        /// Chi tiet theo buong/phong benh
        /// </summary>
        public List<TreatmentBedRoomDashboardRoomSDO> Rooms { get; set; }
    }

    public class TreatmentBedRoomCareLevelSDO
    {
        public long? CareLevelId { get; set; }
        public string CareLevelCode { get; set; }
        public string CareLevelName { get; set; }
        public string DisplayColor { get; set; }
        public long Total { get; set; }
    }

    public class TreatmentBedRoomDashboardRoomSDO
    {
        public TreatmentBedRoomDashboardRoomSDO()
        {
            this.Beds = new List<TreatmentBedRoomDashboardBedSDO>();
        }

        public long BedRoomId { get; set; }
        public string BedRoomCode { get; set; }
        public string BedRoomName { get; set; }
        public List<TreatmentBedRoomDashboardBedSDO> Beds { get; set; }
    }

    public class TreatmentBedRoomDashboardBedSDO
    {
        public long? BedId { get; set; }
        public string BedCode { get; set; }
        public string BedName { get; set; }

        /// <summary>
        /// OCCUPIED: da co benh nhan, EMPTY: giuong trong
        /// </summary>
        public string Status { get; set; }

        public TreatmentBedRoomDashboardTreatmentSDO Treatment { get; set; }
    }

    public class TreatmentBedRoomDashboardTreatmentSDO
    {
        public long TreatmentBedRoomId { get; set; }
        public long TreatmentId { get; set; }
        public string TreatmentCode { get; set; }
        public string PatientCode { get; set; }
        public string Name { get; set; }
        public long? Age { get; set; }
        public string Gender { get; set; }
        public string Diagnosis { get; set; }
        public string DoctorUsername { get; set; }
        public long? CareLevel { get; set; }
        public string CareLevelName { get; set; }
        public string DisplayColor { get; set; }
        public long? Pulse { get; set; }
        public decimal? Temperature { get; set; }
        public string BloodPressure { get; set; }
    }
}
