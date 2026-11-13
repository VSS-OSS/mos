using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSereServ.BedTemp
{
    /// <summary>
    /// Che do chay cua bo phan bo ngay giuong (muc B.3)
    /// </summary>
    enum BedTempAllocateMode
    {
        /// <summary>
        /// Ghi so luong tam tinh (AMOUNT_TEMP). Dung khi dang dieu tri
        /// </summary>
        Temporary = 1,

        /// <summary>
        /// Ghi so luong chinh thuc (AMOUNT), xoa tam tinh, danh dau da xu ly.
        /// Dung khi ket thuc dieu tri
        /// </summary>
        Finalize = 2
    }

    /// <summary>
    /// Tham so dau vao cua bo phan bo (muc B.3.0.2)
    /// </summary>
    class BedTempAllocateParam
    {
        /// <summary>
        /// Ho so dieu tri
        /// </summary>
        internal HIS_TREATMENT Treatment { get; set; }

        /// <summary>
        /// Che do chay
        /// </summary>
        internal BedTempAllocateMode Mode { get; set; }

        /// <summary>
        /// Gio ra vien - thuc te (khi chot) hoac du kien (khi tam tinh)
        /// </summary>
        internal long OutTime { get; set; }

        /// <summary>
        /// Ket qua dieu tri (co the null khi tam tinh giua dot)
        /// </summary>
        internal long? TreatmentResultId { get; set; }

        /// <summary>
        /// Hinh thuc ket thuc (co the null khi tam tinh giua dot)
        /// </summary>
        internal long? TreatmentEndTypeId { get; set; }

        /// <summary>
        /// Ma CSKCB chuyen den.
        /// LUU Y: cot that trong HIS_TREATMENT la MEDI_ORG_CODE,
        /// KHONG phai TRANSFER_OUT_MEDI_ORG_CODE nhu ten truong o API.
        /// TRANSFER_IN_MEDI_ORG_CODE la chieu nguoc lai (noi chuyen BN den vien minh) - khong dung o day
        /// </summary>
        internal string TransferOutMediOrgCode { get; set; }

        /// <summary>
        /// true = chi tinh, khong ghi du lieu (phuc vu xem truoc cua API RecalcBedTemp)
        /// </summary>
        internal bool IsPreview { get; set; }

        /// <summary>
        /// Cac dong can bo dau sua tay truoc khi tinh (chi co tac dung khi khong phai xem truoc)
        /// </summary>
        internal List<long> ResetManualSereServIds { get; set; }

        /// <summary>
        /// Cho phep ke cong kham thay tien giuong.
        /// true tai chuyen khoa / ket thuc dieu tri; false tai API tinh lai tien giuong
        /// (muc B.3.2.1 buoc 5: khong ke cong kham)
        /// </summary>
        internal bool AllowCreateExamService { get; set; }
    }

    /// <summary>
    /// Mot doan khoa: khoang thoi gian benh nhan thuoc mot khoa (muc B.3.0.1).
    /// Mot khoa quay lai lan hai tao doan khoa moi
    /// </summary>
    class BedDepartmentSegment
    {
        internal long DepartmentId { get; set; }
        internal string DepartmentCode { get; set; }
        internal string DepartmentName { get; set; }

        /// <summary>
        /// Gio vao khoa
        /// </summary>
        internal long FromTime { get; set; }

        /// <summary>
        /// Gio ra khoi khoa. HIS_DEPARTMENT_TRAN KHONG co cot gio ra:
        /// khoa khong phai cuoi -> DEPARTMENT_IN_TIME cua ban ghi ke tiep; khoa cuoi -> gio ra vien
        /// </summary>
        internal long ToTime { get; set; }

        /// <summary>
        /// Khoa cap cuu (HIS_DEPARTMENT.IS_EMERGENCY)
        /// </summary>
        internal bool IsEmergency { get; set; }

        /// <summary>
        /// Khoa Gay me hoi suc theo cau hinh BED_TEMP_SURGERY_DEPARTMENT_CODES
        /// </summary>
        internal bool IsSurgeryDepartment { get; set; }

        /// <summary>
        /// Doan bi loai khoi phan bo (doan cap cuu dau tien duoi 4 gio - buoc 2)
        /// </summary>
        internal bool IsExcluded { get; set; }

        /// <summary>
        /// Thu tu doan trong dot, bat dau tu 0
        /// </summary>
        internal int Index { get; set; }
    }

    /// <summary>
    /// Mot dong giuong: dong dich vu giuong gan voi mot doan giuong va mot ngay lich
    /// </summary>
    class BedLine
    {
        /// <summary>
        /// Du lieu goc tu khung nhin dong dich vu giuong
        /// </summary>
        internal V_HIS_SERE_SERV_16 Source { get; set; }

        internal long SereServId { get { return this.Source != null ? this.Source.ID : 0; } }

        /// <summary>
        /// Ngay lich cua dong (yyyyMMdd000000)
        /// </summary>
        internal long InstructionDate { get; set; }

        internal long DepartmentId { get; set; }
        internal string DepartmentName { get; set; }
        internal long? BedId { get; set; }
        internal string BedName { get; set; }

        /// <summary>
        /// Dich vu giuong hien tai
        /// </summary>
        internal long CurrentServiceId { get; set; }
        internal string CurrentServiceName { get; set; }

        /// <summary>
        /// Dich vu giuong de xuat khi doi hang ngoai khoa (null = khong doi)
        /// </summary>
        internal long? ProposedServiceId { get; set; }
        internal string ProposedServiceName { get; set; }

        /// <summary>
        /// So gio nam trong ngay cua doan giuong nay
        /// </summary>
        internal decimal HoursInDay { get; set; }

        /// <summary>
        /// Don gia dang ap dung
        /// </summary>
        internal decimal Price { get; set; }

        /// <summary>
        /// Da duoc nguoi dung sua tay (HIS_SERE_SERV_EXT.IS_BED_AMOUNT_MANUAL)
        /// </summary>
        internal bool IsManual { get; set; }

        /// <summary>
        /// Da thanh toan / da co hoa don -> khong duoc thay doi
        /// </summary>
        internal bool IsPaid { get; set; }

        /// <summary>
        /// So luong hien tai (tam tinh)
        /// </summary>
        internal decimal CurrentAmountTemp { get; set; }

        /// <summary>
        /// So luong do bo phan bo de xuat
        /// </summary>
        internal decimal ProposedAmount { get; set; }

        /// <summary>
        /// Dien giai cach tinh cua dong
        /// </summary>
        internal string CalcNote { get; set; }

        /// <summary>
        /// Ban ghi phan mo rong tuong ung (co the null neu dong chua co)
        /// </summary>
        internal HIS_SERE_SERV_EXT Ext { get; set; }

        internal long? BedLogId { get { return this.Source != null ? this.Source.BED_LOG_ID : null; } }
        internal long? StartTime { get { return this.Source != null ? this.Source.START_TIME : null; } }
        internal long? FinishTime { get { return this.Source != null ? this.Source.FINISH_TIME : null; } }
    }

    /// <summary>
    /// Ket qua chay bo phan bo
    /// </summary>
    class BedTempAllocateResult
    {
        internal BedTempAllocateResult()
        {
            this.Lines = new List<BedLine>();
            this.Warnings = new List<string>();
        }

        /// <summary>
        /// Chay thanh cong hay khong
        /// </summary>
        internal bool Success { get; set; }

        /// <summary>
        /// T - tong so ngay giuong cua dot
        /// </summary>
        internal decimal TotalBedDays { get; set; }

        /// <summary>
        /// Ly do cong 1 ngay (neu co)
        /// </summary>
        internal string PlusOneDayReason { get; set; }

        /// <summary>
        /// Dien giai ve cong kham thay tien giuong
        /// </summary>
        internal string ExamServiceAction { get; set; }

        /// <summary>
        /// Can ke cong kham thay tien giuong (T = 0 va ho so chua co cong kham)
        /// </summary>
        internal bool NeedExamService { get; set; }

        /// <summary>
        /// Khoa duoc ke cong kham (khoa dau tien cua dot, hoac khoa cap cuu theo buoc 2)
        /// </summary>
        internal long? ExamDepartmentId { get; set; }

        /// <summary>
        /// Thieu cau hinh dich vu kham / khong tim thay dich vu / dich vu khong co gia.
        /// Tai ket thuc dieu tri day la dieu kien CHAN; tai chuyen khoa / tinh lai chi canh bao
        /// </summary>
        internal bool MissingExamServiceConfig { get; set; }

        /// <summary>
        /// Da ghi du lieu hay chua
        /// </summary>
        internal bool Applied { get; set; }

        internal List<BedLine> Lines { get; set; }

        internal List<string> Warnings { get; set; }

        internal void AddWarning(string warning)
        {
            if (!string.IsNullOrWhiteSpace(warning) && !this.Warnings.Contains(warning))
            {
                this.Warnings.Add(warning);
            }
        }
    }
}
