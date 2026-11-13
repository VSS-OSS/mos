using System;
using System.Collections.Generic;

namespace MOS.SDO
{
    /// <summary>
    /// Tham so API Tinh lai tien giuong (xem truoc / ap dung) - muc B.3.2.1
    /// </summary>
    public class RecalcBedTempSDO
    {
        /// <summary>
        /// Ho so dieu tri. Bat buoc
        /// </summary>
        public long TreatmentId { get; set; }

        /// <summary>
        /// Phong lam viec cua nguoi thao tac. Bat buoc
        /// </summary>
        public long WorkingRoomId { get; set; }

        /// <summary>
        /// Gio ra vien du kien (yyyyMMddHHmmss). Trong -> gio hien tai
        /// </summary>
        public long? ExpectedOutTime { get; set; }

        /// <summary>
        /// Ket qua dieu tri du kien - de xet dieu kien cong 1 ngay theo ket qua dieu tri
        /// </summary>
        public long? ExpectedTreatmentResultId { get; set; }

        /// <summary>
        /// Hinh thuc ket thuc du kien - de xet dieu kien cong 1 ngay khi chuyen vien
        /// </summary>
        public long? ExpectedTreatmentEndTypeId { get; set; }

        /// <summary>
        /// Ma CSKCB chuyen den du kien - dieu kien cong 1 ngay khi chuyen vien
        /// den co so trong danh sach cau hinh
        /// </summary>
        public string ExpectedTransferOutMediOrgCode { get; set; }

        /// <summary>
        /// true = chi xem ket qua, khong ghi; false = ghi
        /// </summary>
        public bool IsPreview { get; set; }

        /// <summary>
        /// Cac dong can bo dau sua tay truoc khi tinh.
        /// Chi co tac dung khi IsPreview = false
        /// </summary>
        public List<long> ResetManualSereServIds { get; set; }
    }

    /// <summary>
    /// Mot dong giuong trong ket qua tinh lai tien giuong
    /// </summary>
    public class RecalcBedTempLineSDO
    {
        public long SereServId { get; set; }
        public string ServiceReqCode { get; set; }
        public long InstructionDate { get; set; }
        public string DepartmentName { get; set; }
        public string BedName { get; set; }
        public string CurrentServiceName { get; set; }

        /// <summary>
        /// Khac CurrentServiceName khi doi hang ngoai khoa
        /// </summary>
        public string ProposedServiceName { get; set; }

        /// <summary>
        /// So gio nam trong ngay
        /// </summary>
        public decimal HoursInDay { get; set; }

        public decimal CurrentAmountTemp { get; set; }
        public decimal ProposedAmount { get; set; }
        public decimal Price { get; set; }

        /// <summary>
        /// Dong da duoc nguoi dung sua tay
        /// </summary>
        public bool IsManual { get; set; }

        /// <summary>
        /// Dong da thanh toan / da co hoa don
        /// </summary>
        public bool IsPaid { get; set; }

        /// <summary>
        /// Dien giai cach tinh
        /// </summary>
        public string CalcNote { get; set; }
    }

    /// <summary>
    /// Ket qua API Tinh lai tien giuong
    /// </summary>
    public class RecalcBedTempResultSDO
    {
        public RecalcBedTempResultSDO()
        {
            this.Lines = new List<RecalcBedTempLineSDO>();
            this.Warnings = new List<string>();
        }

        /// <summary>
        /// T - tong so ngay giuong cua dot
        /// </summary>
        public decimal TotalBedDays { get; set; }

        /// <summary>
        /// Ly do cong 1 ngay (neu co)
        /// </summary>
        public string PlusOneDayReason { get; set; }

        /// <summary>
        /// "Da co cong kham" / "Se ke cong kham {ten}" / "Thieu cau hinh dich vu kham" / trong
        /// </summary>
        public string ExamServiceAction { get; set; }

        /// <summary>
        /// Danh sach dong giuong cua dot
        /// </summary>
        public List<RecalcBedTempLineSDO> Lines { get; set; }

        /// <summary>
        /// Canh bao tong hop
        /// </summary>
        public List<string> Warnings { get; set; }

        /// <summary>
        /// true khi IsPreview = false va da ghi thanh cong
        /// </summary>
        public bool Applied { get; set; }
    }
}
