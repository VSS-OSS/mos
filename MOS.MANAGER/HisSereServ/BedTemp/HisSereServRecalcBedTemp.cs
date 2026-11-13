using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisTreatment;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisSereServ.BedTemp
{
    /// <summary>
    /// API Tinh lai tien giuong - xem truoc / ap dung (muc B.3.2.1).
    ///
    /// Ket qua xem truoc KHONG duoc luu: moi lan goi deu tinh lai tu du lieu hien tai.
    /// Khi IsPreview = false, luon tinh lai tu dau chu khong ghi lai ket qua
    /// ma lan xem truoc da tra ve - vi du lieu co the da thay doi giua hai lan goi
    /// </summary>
    class HisSereServRecalcBedTemp : BusinessBase
    {
        private BedTempAllocator allocator;

        internal HisSereServRecalcBedTemp()
            : base()
        {
        }

        internal HisSereServRecalcBedTemp(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(RecalcBedTempSDO data, ref RecalcBedTempResultSDO resultData)
        {
            bool result = false;
            try
            {
                HIS_TREATMENT treatment = null;
                WorkPlaceSDO workPlace = null;

                bool valid = true;
                valid = valid && IsNotNull(data);
                valid = valid && this.HasWorkPlaceInfo(data.WorkingRoomId, ref workPlace);
                valid = valid && this.IsValidTreatment(data, ref treatment);
                valid = valid && this.IsValidPolicy();
                valid = valid && this.IsValidExpectedOutTime(data, treatment);
                valid = valid && this.IsValidResetManualIds(data, treatment);

                if (!valid)
                {
                    return false;
                }

                long outTime = data.ExpectedOutTime.HasValue && data.ExpectedOutTime.Value > 0
                    ? data.ExpectedOutTime.Value
                    : (Inventec.Common.DateTime.Get.Now() ?? 0);

                BedTempAllocateParam allocateParam = new BedTempAllocateParam();
                allocateParam.Treatment = treatment;
                allocateParam.Mode = BedTempAllocateMode.Temporary;
                allocateParam.OutTime = outTime;
                allocateParam.TreatmentResultId = data.ExpectedTreatmentResultId;
                allocateParam.TreatmentEndTypeId = data.ExpectedTreatmentEndTypeId;
                allocateParam.TransferOutMediOrgCode = data.ExpectedTransferOutMediOrgCode;
                allocateParam.IsPreview = data.IsPreview;
                allocateParam.ResetManualSereServIds = data.ResetManualSereServIds;
                //Khong ke cong kham o API nay - viec ke cong kham chi thuc hien
                //tai chuyen khoa / ket thuc dieu tri (muc B.3.2.1 buoc 5)
                allocateParam.AllowCreateExamService = false;

                this.allocator = new BedTempAllocator(param);
                BedTempAllocateResult allocateResult = this.allocator.Run(allocateParam);

                if (allocateResult == null || !allocateResult.Success)
                {
                    if (this.allocator != null)
                    {
                        this.allocator.RollbackData();
                    }
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param,
                        MOS.LibraryMessage.Message.Enum.HisTreatment_TinhTienGiuongThatBai);
                    return false;
                }

                resultData = this.PackResult(allocateResult);
                result = true;

                //Ghi nhat ky su kien khi ap dung
                if (!data.IsPreview && allocateResult.Applied)
                {
                    new EventLogGenerator(EventLog.Enum.HisSereServ_CapNhatSoLuongGiuongTamTinh)
                        .TreatmentCode(treatment.TREATMENT_CODE).Run();
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        /// <summary>
        /// Ho so ton tai, dien noi tru, chua ket thuc
        /// </summary>
        private bool IsValidTreatment(RecalcBedTempSDO data, ref HIS_TREATMENT treatment)
        {
            HisTreatmentCheck checker = new HisTreatmentCheck(param);
            if (!checker.VerifyId(data.TreatmentId, ref treatment))
            {
                return false;
            }

            if (treatment.TDL_TREATMENT_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNOITRU
                || treatment.IS_ACTIVE != Constant.IS_TRUE
                || treatment.OUT_TIME.HasValue)
            {
                MOS.MANAGER.Base.MessageUtil.SetMessage(param,
                    MOS.LibraryMessage.Message.Enum.HisTreatment_HoSoKhongHopLeDeTinhLaiTienGiuong);
                return false;
            }

            //Ho so phai thoa dieu kien ap dung bo phan bo
            if (!BedTempAllocator.CanRun(treatment))
            {
                MOS.MANAGER.Base.MessageUtil.SetMessage(param,
                    MOS.LibraryMessage.Message.Enum.HisTreatment_HoSoKhongHopLeDeTinhLaiTienGiuong);
                return false;
            }

            return true;
        }

        private bool IsValidPolicy()
        {
            if (HisSereServCFG.BED_TEMP_POLICY_OPTION != BedTempAllocator.POLICY_BB2885)
            {
                MOS.MANAGER.Base.MessageUtil.SetMessage(param,
                    MOS.LibraryMessage.Message.Enum.HisTreatment_ChuaBatChinhSachTinhNgayGiuong);
                return false;
            }
            return true;
        }

        /// <summary>
        /// Gio ra vien du kien phai sau gio vao dieu tri noi tru
        /// </summary>
        private bool IsValidExpectedOutTime(RecalcBedTempSDO data, HIS_TREATMENT treatment)
        {
            if (!data.ExpectedOutTime.HasValue || data.ExpectedOutTime.Value <= 0)
            {
                return true;
            }

            if (!treatment.CLINICAL_IN_TIME.HasValue)
            {
                return true;
            }

            if (data.ExpectedOutTime.Value < treatment.CLINICAL_IN_TIME.Value)
            {
                MOS.MANAGER.Base.MessageUtil.SetMessage(param,
                    MOS.LibraryMessage.Message.Enum.HisTreatment_ThoiGianRaVienDuKienKhongHopLe);
                return false;
            }

            return true;
        }

        /// <summary>
        /// Cac dong bo sua tay phai thuoc ho so, la dong giuong, chua thanh toan
        /// </summary>
        private bool IsValidResetManualIds(RecalcBedTempSDO data, HIS_TREATMENT treatment)
        {
            if (data.IsPreview || !IsNotNullOrEmpty(data.ResetManualSereServIds))
            {
                return true;
            }

            HisSereServView16FilterQuery filter = new HisSereServView16FilterQuery();
            filter.TREATMENT_ID = treatment.ID;
            filter.SERVICE_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__G;

            List<V_HIS_SERE_SERV_16> bedLines = new HisSereServGet(param).GetView16(filter);
            if (!IsNotNullOrEmpty(bedLines))
            {
                return true;
            }

            foreach (long id in data.ResetManualSereServIds)
            {
                V_HIS_SERE_SERV_16 line = bedLines.FirstOrDefault(o => o.ID == id);
                if (line != null && line.INVOICE_ID.HasValue)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param,
                        MOS.LibraryMessage.Message.Enum.HisTreatment_KhongBoDuocSuaTayDongDaThanhToan,
                        line.TDL_SERVICE_REQ_CODE);
                    return false;
                }
            }

            return true;
        }

        private RecalcBedTempResultSDO PackResult(BedTempAllocateResult allocateResult)
        {
            RecalcBedTempResultSDO result = new RecalcBedTempResultSDO();
            result.TotalBedDays = allocateResult.TotalBedDays;
            result.PlusOneDayReason = allocateResult.PlusOneDayReason;
            result.ExamServiceAction = allocateResult.ExamServiceAction;
            result.Applied = allocateResult.Applied;
            result.Warnings = allocateResult.Warnings ?? new List<string>();

            if (allocateResult.Lines != null)
            {
                foreach (BedLine line in allocateResult.Lines)
                {
                    RecalcBedTempLineSDO lineSdo = new RecalcBedTempLineSDO();
                    lineSdo.SereServId = line.SereServId;
                    lineSdo.ServiceReqCode = line.Source != null ? line.Source.TDL_SERVICE_REQ_CODE : null;
                    lineSdo.InstructionDate = line.InstructionDate;
                    lineSdo.DepartmentName = line.DepartmentName;
                    lineSdo.BedName = line.BedName;
                    lineSdo.CurrentServiceName = line.CurrentServiceName;
                    lineSdo.ProposedServiceName = line.ProposedServiceName;
                    lineSdo.HoursInDay = line.HoursInDay;
                    lineSdo.CurrentAmountTemp = line.CurrentAmountTemp;
                    lineSdo.ProposedAmount = line.ProposedAmount;
                    lineSdo.Price = line.Price;
                    lineSdo.IsManual = line.IsManual;
                    lineSdo.IsPaid = line.IsPaid;
                    lineSdo.CalcNote = line.CalcNote;

                    result.Lines.Add(lineSdo);
                }
            }

            return result;
        }
    }
}
