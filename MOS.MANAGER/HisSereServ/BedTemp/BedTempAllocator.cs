using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisDepartmentTran;
using MOS.MANAGER.HisSereServExt;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisSereServ.BedTemp
{
    /// <summary>
    /// Bo phan bo ngay giuong theo Bien ban 2885/BB-BM (muc B.3.0).
    /// Dung chung cho chuyen khoa, ket thuc dieu tri, sua lich su giuong va API tinh lai tien giuong.
    ///
    /// Nguyen tac thuc thi (muc B.3):
    /// - Tinh toan bo trong bo nho -> gom thay doi -> ghi mot lan o cuoi
    /// - Tra ket qua thanh cong/that bai cho nghiep vu goi; nghiep vu goi PHAI kiem tra
    /// - Truyen gia tri qua tham so, khong ghep chuoi
    /// - Ghi dau sua tay / dien giai theo kieu co thi cap nhat, chua co thi tao moi
    /// - Doc phan mo rong bang mot luot rieng theo ma ho so, ghep trong bo nho theo ma dong dich vu
    /// </summary>
    class BedTempAllocator : BusinessBase
    {
        /// <summary>
        /// Gia tri cua cau hinh chinh sach khi ap dung Bien ban 2885
        /// </summary>
        internal const int POLICY_BB2885 = 1;

        /// <summary>
        /// Do dai toi da cua cot BED_CALC_NOTE: VARCHAR2(2000 BYTE)
        /// </summary>
        private const int CALC_NOTE_MAX_BYTE = 2000;

        private HisSereServExtCreate hisSereServExtCreate;
        private HisSereServExtUpdate hisSereServExtUpdate;
        private BedTempExamProcessor examProcessor;

        internal BedTempAllocator()
            : base()
        {
            this.Init();
        }

        internal BedTempAllocator(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisSereServExtCreate = new HisSereServExtCreate(param);
            this.hisSereServExtUpdate = new HisSereServExtUpdate(param);
        }

        /// <summary>
        /// Dieu kien chay bo phan bo (muc B.3.0.10) - phai du ca 5 dieu kien.
        /// Thieu bat ky dieu kien nao -> giu nguyen hanh vi hien tai, khong phat sinh truy van nao
        /// </summary>
        internal static bool CanRun(HIS_TREATMENT treatment)
        {
            return HisSereServCFG.BED_TEMP_POLICY_OPTION == POLICY_BB2885
                && HisSereServCFG.IS_USING_BED_TEMP
                && treatment != null
                && treatment.TDL_TREATMENT_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNOITRU
                && treatment.CLINICAL_IN_TIME.HasValue
                && treatment.IS_OLD_TEMP_BED != Constant.IS_TRUE;
        }

        /// <summary>
        /// Chay bo phan bo. Luon tra ve doi tuong ket qua (khong bao gio null);
        /// kiem tra thuoc tinh Success de biet thanh cong hay khong
        /// </summary>
        internal BedTempAllocateResult Run(BedTempAllocateParam data)
        {
            BedTempAllocateResult result = new BedTempAllocateResult();
            try
            {
                if (data == null || !CanRun(data.Treatment))
                {
                    //Khong thoa dieu kien chay - khong phai loi
                    result.Success = true;
                    return result;
                }

                HIS_TREATMENT treatment = data.Treatment;
                long inTime = treatment.CLINICAL_IN_TIME.Value;

                if (data.OutTime <= 0 || data.OutTime < inTime)
                {
                    result.Success = false;
                    result.AddWarning("Thoi gian ra vien khong hop le de tinh tien giuong");
                    return result;
                }

                //B1: Tinh T
                string plusOneDayReason;
                result.TotalBedDays = BedTempCalculator.CalcTotalBedDays(inTime, data.OutTime,
                    data.TreatmentResultId, data.TreatmentEndTypeId, data.TransferOutMediOrgCode,
                    treatment.IS_EMERGENCY == Constant.IS_TRUE, out plusOneDayReason);
                result.PlusOneDayReason = plusOneDayReason;

                //Doc du lieu cua dot - gom mot luot theo ho so
                List<V_HIS_SERE_SERV_16> bedSereServs = this.LoadBedSereServs(treatment.ID);
                List<HIS_SERE_SERV_EXT> exts = new HisSereServExtGet(param).GetByTreatmentId(treatment.ID);
                List<BedDepartmentSegment> segments = this.BuildDepartmentSegments(treatment, data.OutTime, result);

                //Bo dau sua tay cho cac dong duoc chi dinh truoc khi tinh
                if (!data.IsPreview && IsNotNullOrEmpty(data.ResetManualSereServIds))
                {
                    exts = this.ResetManualFlags(data.ResetManualSereServIds, exts, result);
                }

                //Ghep dong giuong voi phan mo rong trong bo nho (muc B.2.3)
                List<BedLine> lines = this.BuildBedLines(bedSereServs, exts, segments, data.OutTime, result);
                result.Lines = lines;

                //B2: Cong kham thay tien giuong
                this.ProcessExamService(result, segments, lines, treatment);

                //B6: Giuong ngoai khoa - chay TRUOC khi phan bo theo ngay
                //vi no co the doi moc doan khoa (quy tac 1) va doi dich vu giuong (quy tac 8)
                if (!new BedTempSurgeryProcessor(param).Run(treatment, lines, segments, result))
                {
                    result.Success = false;
                    return result;
                }

                //B3-B5: Phan bo theo tung ngay lich
                this.AllocateByDays(result, lines, segments, inTime, data.OutTime);

                //Xem truoc -> khong ghi
                if (data.IsPreview)
                {
                    result.Success = true;
                    return result;
                }

                //B7: Ghi mot lan o cuoi
                result.Success = this.WriteResult(lines, data.Mode, result);

                //Ke cong kham thay tien giuong (chi thuc hien tai chuyen khoa / ket thuc,
                //KHONG thuc hien o API tinh lai tien giuong - muc B.3.2.1 buoc 5)
                if (result.Success && result.NeedExamService && data.AllowCreateExamService
                    && !result.MissingExamServiceConfig && result.ExamDepartmentId.HasValue)
                {
                    this.examProcessor = new BedTempExamProcessor(param);
                    if (!this.examProcessor.Run(treatment, result.ExamDepartmentId.Value, inTime, result))
                    {
                        result.Success = false;
                    }
                }

                result.Applied = result.Success;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result.Success = false;
            }
            return result;
        }

        /// <summary>
        /// Doc cac dong dich vu giuong cua dot.
        /// Chi xu ly dong giuong sinh tu lich su giuong (co BED_LOG_ID) - muc B.3.0.9 quy tac 5
        /// </summary>
        private List<V_HIS_SERE_SERV_16> LoadBedSereServs(long treatmentId)
        {
            HisSereServView16FilterQuery filter = new HisSereServView16FilterQuery();
            filter.TREATMENT_ID = treatmentId;
            filter.SERVICE_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__G;
            filter.HAS_BED_LOG_ID = true;

            List<V_HIS_SERE_SERV_16> result = new HisSereServGet(param).GetView16(filter);
            //TK-609: bed services having bed amount group keep their amount, not allocated by bed temp
            if (result != null)
            {
                result = result.Where(o => !MOS.MANAGER.HisBedLog.HisBedLogUtil.IsBedAmountGroupService(o.SERVICE_ID)).ToList();
            }
            return result ?? new List<V_HIS_SERE_SERV_16>();
        }

        /// <summary>
        /// Dung danh sach doan khoa tu lich su chuyen khoa (muc B.3.0.1).
        /// HIS_DEPARTMENT_TRAN KHONG co cot gio ra khoa: gio ra cua doan truoc
        /// = DEPARTMENT_IN_TIME cua doan ke tiep; doan cuoi ket thuc tai gio ra vien
        /// </summary>
        private List<BedDepartmentSegment> BuildDepartmentSegments(HIS_TREATMENT treatment, long outTime, BedTempAllocateResult result)
        {
            List<BedDepartmentSegment> segments = new List<BedDepartmentSegment>();

            List<HIS_DEPARTMENT_TRAN> trans = new HisDepartmentTranGet(param).GetByTreatmentId(treatment.ID);
            if (trans == null || trans.Count == 0)
            {
                result.AddWarning("Ho so khong co lich su chuyen khoa - khong phan bo duoc ngay giuong");
                return segments;
            }

            List<HIS_DEPARTMENT_TRAN> ordered = trans
                .Where(o => o.DEPARTMENT_IN_TIME.HasValue)
                .OrderBy(o => o.DEPARTMENT_IN_TIME.Value)
                .ToList();

            List<string> surgeryCodes = HisSereServCFG.BED_TEMP_SURGERY_DEPARTMENT_CODES;

            for (int i = 0; i < ordered.Count; i++)
            {
                HIS_DEPARTMENT_TRAN tran = ordered[i];
                HIS_DEPARTMENT department = HisDepartmentCFG.DATA != null
                    ? HisDepartmentCFG.DATA.FirstOrDefault(o => o.ID == tran.DEPARTMENT_ID)
                    : null;

                long toTime = (i < ordered.Count - 1)
                    ? ordered[i + 1].DEPARTMENT_IN_TIME.Value
                    : outTime;

                BedDepartmentSegment segment = new BedDepartmentSegment();
                segment.Index = i;
                segment.DepartmentId = tran.DEPARTMENT_ID;
                segment.DepartmentCode = department != null ? department.DEPARTMENT_CODE : null;
                segment.DepartmentName = department != null ? department.DEPARTMENT_NAME : null;
                segment.FromTime = tran.DEPARTMENT_IN_TIME.Value;
                segment.ToTime = toTime > tran.DEPARTMENT_IN_TIME.Value ? toTime : tran.DEPARTMENT_IN_TIME.Value;
                segment.IsEmergency = department != null && department.IS_EMERGENCY == Constant.IS_TRUE;
                segment.IsSurgeryDepartment = department != null
                    && !string.IsNullOrWhiteSpace(department.DEPARTMENT_CODE)
                    && surgeryCodes != null
                    && surgeryCodes.Any(o => string.Equals(o, department.DEPARTMENT_CODE, StringComparison.OrdinalIgnoreCase));

                segments.Add(segment);
            }

            //B2 quy tac 2: khoa dau tien cua dot la khoa cap cuu va doan do < 4 gio
            //-> doan nay khong tham gia phan bo giuong
            BedDepartmentSegment first = segments.FirstOrDefault();
            if (first != null && first.IsEmergency)
            {
                DateTime? from = BedTempCalculator.ToMinute(first.FromTime);
                DateTime? to = BedTempCalculator.ToMinute(first.ToTime);
                if (from.HasValue && to.HasValue
                    && (to.Value - from.Value).TotalHours < BedTempCalculator.HOURS_THRESHOLD)
                {
                    first.IsExcluded = true;
                }
            }

            return segments;
        }

        /// <summary>
        /// Bo dau sua tay cho cac dong duoc chi dinh (muc B.3.2.1 buoc 3).
        /// Tra ve danh sach phan mo rong da cap nhat trong bo nho
        /// </summary>
        private List<HIS_SERE_SERV_EXT> ResetManualFlags(List<long> sereServIds, List<HIS_SERE_SERV_EXT> exts, BedTempAllocateResult result)
        {
            if (exts == null)
            {
                return new List<HIS_SERE_SERV_EXT>();
            }

            foreach (long id in sereServIds)
            {
                HIS_SERE_SERV_EXT ext = exts.FirstOrDefault(o => o.SERE_SERV_ID == id);
                if (ext == null)
                {
                    continue;
                }

                //Bo dau sua tay -> ghi null, khong ghi 0
                ext.IS_BED_AMOUNT_MANUAL = null;
                if (!this.hisSereServExtUpdate.Update(ext, false))
                {
                    result.AddWarning(string.Format("Khong bo duoc dau sua tay cua dong dich vu {0}", id));
                }
            }

            return exts;
        }

        /// <summary>
        /// Ghep dong giuong voi phan mo rong trong bo nho (muc B.2.3).
        /// Dong giuong la goc; dong nao khong co ban ghi mo rong thi coi nhu chua sua tay, chua co dien giai
        /// </summary>
        private List<BedLine> BuildBedLines(List<V_HIS_SERE_SERV_16> sereServs, List<HIS_SERE_SERV_EXT> exts,
            List<BedDepartmentSegment> segments, long outTime, BedTempAllocateResult result)
        {
            List<BedLine> lines = new List<BedLine>();
            if (sereServs == null || sereServs.Count == 0)
            {
                return lines;
            }

            //Chi lay ban ghi mo rong con hieu luc; nhieu ban ghi cho cung mot dong -> lay ban ghi moi nhat
            Dictionary<long, HIS_SERE_SERV_EXT> extMap = new Dictionary<long, HIS_SERE_SERV_EXT>();
            if (exts != null)
            {
                foreach (HIS_SERE_SERV_EXT ext in exts.Where(o => o.IS_DELETE != Constant.IS_TRUE))
                {
                    HIS_SERE_SERV_EXT existed;
                    if (extMap.TryGetValue(ext.SERE_SERV_ID, out existed))
                    {
                        result.AddWarning(string.Format("Dong dich vu {0} co nhieu ban ghi mo rong - lay ban ghi moi nhat", ext.SERE_SERV_ID));
                        if ((ext.MODIFY_TIME ?? ext.CREATE_TIME ?? 0) <= (existed.MODIFY_TIME ?? existed.CREATE_TIME ?? 0))
                        {
                            continue;
                        }
                        extMap[ext.SERE_SERV_ID] = ext;
                    }
                    else
                    {
                        extMap.Add(ext.SERE_SERV_ID, ext);
                    }
                }
            }

            foreach (V_HIS_SERE_SERV_16 ss in sereServs.OrderBy(o => o.TDL_INTRUCTION_TIME))
            {
                BedDepartmentSegment segment = this.FindSegment(segments, ss);

                HIS_SERE_SERV_EXT ext;
                extMap.TryGetValue(ss.ID, out ext);

                HIS_BED bed = (ss.BED_ID.HasValue && HisBedCFG.DATA != null)
                    ? HisBedCFG.DATA.FirstOrDefault(o => o.ID == ss.BED_ID.Value)
                    : null;

                BedLine line = new BedLine();
                line.Source = ss;
                line.InstructionDate = ss.TDL_INTRUCTION_DATE;
                line.DepartmentId = ss.TDL_REQUEST_DEPARTMENT_ID;
                line.DepartmentName = segment != null ? segment.DepartmentName : null;
                line.BedId = ss.BED_ID;
                line.BedName = bed != null ? bed.BED_NAME : null;
                line.CurrentServiceId = ss.SERVICE_ID;
                line.CurrentServiceName = ss.TDL_SERVICE_NAME;
                line.Price = ss.PRIMARY_PRICE ?? ss.PRICE;
                line.CurrentAmountTemp = ss.AMOUNT_TEMP ?? 0;
                line.Ext = ext;
                line.IsManual = ext != null && ext.IS_BED_AMOUNT_MANUAL == Constant.IS_TRUE;
                line.IsPaid = ss.INVOICE_ID.HasValue;

                lines.Add(line);
            }

            return lines;
        }

        /// <summary>
        /// Tim doan khoa chua dong giuong, dua vao khoa chi dinh va gio y lenh
        /// </summary>
        private BedDepartmentSegment FindSegment(List<BedDepartmentSegment> segments, V_HIS_SERE_SERV_16 ss)
        {
            if (segments == null || segments.Count == 0)
            {
                return null;
            }

            return segments.FirstOrDefault(o => o.DepartmentId == ss.TDL_REQUEST_DEPARTMENT_ID
                    && ss.TDL_INTRUCTION_TIME >= o.FromTime && ss.TDL_INTRUCTION_TIME <= o.ToTime)
                ?? segments.FirstOrDefault(o => o.DepartmentId == ss.TDL_REQUEST_DEPARTMENT_ID);
        }

        /// <summary>
        /// B2 - Cong kham thay tien giuong (muc B.3.0.4)
        /// </summary>
        private void ProcessExamService(BedTempAllocateResult result, List<BedDepartmentSegment> segments,
            List<BedLine> lines, HIS_TREATMENT treatment)
        {
            //Truong hop 1: T = 0 -> moi dong giuong cua dot = 0
            if (result.TotalBedDays <= 0)
            {
                BedDepartmentSegment first = segments.FirstOrDefault();
                result.NeedExamService = true;
                result.ExamDepartmentId = first != null ? (long?)first.DepartmentId : null;
            }
            else
            {
                //Truong hop 2: doan cap cuu dau tien < 4 gio -> can cong kham cho khoa cap cuu
                BedDepartmentSegment excluded = segments.FirstOrDefault(o => o.IsExcluded);
                if (excluded != null)
                {
                    result.NeedExamService = true;
                    result.ExamDepartmentId = excluded.DepartmentId;
                }
            }

            if (!result.NeedExamService)
            {
                result.ExamServiceAction = null;
                return;
            }

            //Ho so da co cong kham con hieu luc -> giu nguyen, khong ke them
            if (this.HasExistingExamService(treatment.ID))
            {
                result.NeedExamService = false;
                result.ExamServiceAction = "Da co cong kham";
                return;
            }

            //Kiem tra cau hinh dich vu kham
            string examServiceCode = HisSereServCFG.BED_TEMP_EXAM_SERVICE_CODE;
            if (string.IsNullOrWhiteSpace(examServiceCode))
            {
                result.MissingExamServiceConfig = true;
                result.ExamServiceAction = "Thieu cau hinh dich vu kham";
                result.AddWarning("Chua cau hinh dich vu kham dung thay tien giuong cho truong hop dieu tri duoi 4 gio");
                return;
            }

            V_HIS_SERVICE examService = HisServiceCFG.DATA_VIEW != null
                ? HisServiceCFG.DATA_VIEW.FirstOrDefault(o => o.SERVICE_CODE == examServiceCode)
                : null;
            if (examService == null)
            {
                result.MissingExamServiceConfig = true;
                result.ExamServiceAction = "Thieu cau hinh dich vu kham";
                result.AddWarning(string.Format("Khong tim thay dich vu kham co ma {0} trong danh muc", examServiceCode));
                return;
            }

            result.ExamServiceAction = string.Format("Se ke cong kham {0}", examService.SERVICE_NAME);
        }

        /// <summary>
        /// Ho so da co cong kham con hieu luc hay chua
        /// </summary>
        private bool HasExistingExamService(long treatmentId)
        {
            HisSereServFilterQuery filter = new HisSereServFilterQuery();
            filter.TREATMENT_ID = treatmentId;
            filter.TDL_SERVICE_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__KH;

            List<HIS_SERE_SERV> exams = new HisSereServGet(param).Get(filter);
            return IsNotNullOrEmpty(exams);
        }

        /// <summary>
        /// B3-B5 - Phan bo theo tung ngay lich (muc B.3.0.5 den B.3.0.7)
        /// </summary>
        private void AllocateByDays(BedTempAllocateResult result, List<BedLine> lines,
            List<BedDepartmentSegment> segments, long inTime, long outTime)
        {
            //T = 0 -> moi dong = 0
            if (result.TotalBedDays <= 0)
            {
                lines.ForEach(o =>
                {
                    if (!o.IsManual && !o.IsPaid)
                    {
                        o.ProposedAmount = 0;
                        o.CalcNote = "Dot dieu tri duoi 4 gio - khong tinh tien giuong";
                    }
                });
                return;
            }

            DateTime? inDate = BedTempCalculator.ToMinute(inTime);
            DateTime? outDate = BedTempCalculator.ToMinute(outTime);
            if (!inDate.HasValue || !outDate.HasValue)
            {
                return;
            }

            decimal allocated = 0;
            DateTime day = inDate.Value.Date;

            while (day <= outDate.Value.Date)
            {
                bool isLastDay = day == outDate.Value.Date;
                decimal quota = BedTempCalculator.CalcDayQuota(isLastDay, result.TotalBedDays, allocated);

                long dayNumber = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(day) ?? 0;
                List<BedLine> dayLines = lines.Where(o => o.InstructionDate == dayNumber).ToList();

                decimal used = this.AllocateOneDay(result, dayLines, segments, day, quota);
                allocated += used;

                day = day.AddDays(1);
            }
        }

        /// <summary>
        /// Phan bo cho mot ngay lich. Tra ve tong so luong da phan bo trong ngay
        /// </summary>
        private decimal AllocateOneDay(BedTempAllocateResult result, List<BedLine> dayLines,
            List<BedDepartmentSegment> segments, DateTime day, decimal quota)
        {
            if (dayLines == null || dayLines.Count == 0)
            {
                return 0;
            }

            string dayStr = day.ToString("dd/MM/yyyy");

            //Quy tac 3-4 (muc B.3.0.9): dong sua tay / da thanh toan giu nguyen,
            //phan cua no tru vao quy cua ngay
            decimal fixedAmount = 0;
            List<BedLine> fixedLines = dayLines.Where(o => o.IsManual || o.IsPaid).ToList();
            foreach (BedLine line in fixedLines)
            {
                decimal keep = line.CurrentAmountTemp;
                line.ProposedAmount = keep;
                line.CalcNote = line.IsPaid ? "Da thanh toan - giu nguyen" : "Sua tay - giu nguyen";
                fixedAmount += keep;

                if (line.IsPaid)
                {
                    result.AddWarning(string.Format("Ngay {0}: co dong giuong da thanh toan - khong tinh lai", dayStr));
                }
            }

            decimal remainQuota = quota - fixedAmount;
            if (remainQuota < 0)
            {
                remainQuota = 0;
                result.AddWarning(string.Format("Ngay {0} vuot quy do sua tay", dayStr));
            }

            List<BedLine> freeLines = dayLines.Where(o => !o.IsManual && !o.IsPaid).ToList();
            if (freeLines.Count == 0)
            {
                return fixedAmount;
            }

            if (remainQuota <= 0)
            {
                freeLines.ForEach(o =>
                {
                    o.ProposedAmount = 0;
                    o.CalcNote = string.Format("Ngay {0}: het quy ngay", dayStr);
                });
                return fixedAmount;
            }

            //Gom theo khoa tham gia trong ngay
            List<BedDayDepartment> departments = this.BuildDayDepartments(freeLines, segments, day, result, dayStr);
            if (departments.Count == 0)
            {
                return fixedAmount;
            }

            //B4: chon khoa
            BedTempDaySelector.AssignDepartmentPortions(departments, remainQuota, 0);

            //B5: chon loai giuong trong tung khoa
            decimal used = fixedAmount;
            foreach (BedDayDepartment department in departments)
            {
                BedTempDaySelector.AssignBedTypeAmounts(department);
                used += department.Lines.Sum(o => o.ProposedAmount);

                string note = string.Format("Ngay {0}: {1} khoa tham gia, {2} nhan {3}",
                    dayStr, departments.Count, department.DepartmentName, FormatPortion(department.Portion));
                department.Lines.ForEach(o => o.CalcNote = note);
            }

            return used;
        }

        /// <summary>
        /// Gom cac dong giuong cua ngay theo khoa tham gia.
        /// Doan cap cuu dau tien duoi 4 gio da bi loai o buoc 2 thi khong tham gia
        /// </summary>
        private List<BedDayDepartment> BuildDayDepartments(List<BedLine> dayLines, List<BedDepartmentSegment> segments,
            DateTime day, BedTempAllocateResult result, string dayStr)
        {
            List<BedDayDepartment> departments = new List<BedDayDepartment>();

            //Bo cac dong thuoc doan khoa da bi loai
            List<long> excludedDepartmentIds = segments != null
                ? segments.Where(o => o.IsExcluded).Select(o => o.DepartmentId).ToList()
                : new List<long>();

            var groups = dayLines
                .Where(o => !excludedDepartmentIds.Contains(o.DepartmentId))
                .GroupBy(o => o.DepartmentId)
                .ToList();

            foreach (var g in groups)
            {
                List<BedLine> groupLines = g.ToList();

                //Gio nam cua khoa trong ngay: tong gio cac doan giuong cat theo ngay
                foreach (BedLine line in groupLines)
                {
                    long from = line.StartTime ?? line.Source.TDL_INTRUCTION_TIME;
                    long to = line.FinishTime ?? Inventec.Common.DateTime.Get.Now() ?? from;
                    line.HoursInDay = BedTempCalculator.CalcHoursInDay(from, to, day);
                }

                BedDepartmentSegment segment = segments != null
                    ? segments.FirstOrDefault(o => o.DepartmentId == g.Key)
                    : null;

                BedDayDepartment department = new BedDayDepartment();
                department.DepartmentId = g.Key;
                department.DepartmentName = groupLines.First().DepartmentName;
                department.HoursInDay = groupLines.Sum(o => o.HoursInDay);
                department.Price = groupLines.Max(o => o.Price);
                department.Order = segment != null ? segment.Index : int.MaxValue;
                department.Lines = groupLines;

                departments.Add(department);
            }

            //Khoa co doan khoa cat qua ngay nhung khong co dong giuong nao -> canh bao
            if (segments != null)
            {
                foreach (BedDepartmentSegment segment in segments.Where(o => !o.IsExcluded))
                {
                    if (BedTempCalculator.CalcHoursInDay(segment.FromTime, segment.ToTime, day) <= 0)
                    {
                        continue;
                    }
                    if (departments.Any(o => o.DepartmentId == segment.DepartmentId))
                    {
                        continue;
                    }
                    result.AddWarning(string.Format("Khoa {0} khong co lich su giuong ngay {1}",
                        segment.DepartmentName, dayStr));
                }
            }

            return departments.OrderBy(o => o.Order).ToList();
        }

        private static string FormatPortion(decimal portion)
        {
            if (portion == 0.5m)
            {
                return "1/2";
            }
            return portion.ToString("0.##");
        }

        /// <summary>
        /// B7 - Ghi ket qua mot lan o cuoi (muc B.3.0.9).
        /// Che do tam tinh: ghi AMOUNT_TEMP. Che do chot: ghi AMOUNT, xoa AMOUNT_TEMP, danh dau da xu ly
        /// </summary>
        private bool WriteResult(List<BedLine> lines, BedTempAllocateMode mode, BedTempAllocateResult result)
        {
            try
            {
                List<string> sqls = new List<string>();
                Dictionary<string, object> sqlParams = new Dictionary<string, object>();

                foreach (BedLine line in lines)
                {
                    //Dong da thanh toan: khong thay doi
                    if (line.IsPaid)
                    {
                        continue;
                    }

                    string sql;
                    if (mode == BedTempAllocateMode.Finalize)
                    {
                        //Dong sua tay -> so luong chinh thuc = so luong tam tinh da sua
                        decimal amount = line.IsManual ? line.CurrentAmountTemp : line.ProposedAmount;
                        sql = string.Format(
                            "UPDATE HIS_SERE_SERV SET AMOUNT = :{0}, AMOUNT_TEMP = NULL, IS_TEMP_BED_PROCESSED = 1 WHERE ID = :{1}",
                            SqlBind.AddP(sqlParams, amount),
                            SqlBind.AddP(sqlParams, line.SereServId));
                    }
                    else
                    {
                        //Che do tam tinh: dong sua tay giu nguyen, khong ghi de
                        if (line.IsManual)
                        {
                            continue;
                        }
                        sql = string.Format(
                            "UPDATE HIS_SERE_SERV SET AMOUNT_TEMP = :{0} WHERE ID = :{1}",
                            SqlBind.AddP(sqlParams, line.ProposedAmount),
                            SqlBind.AddP(sqlParams, line.SereServId));
                    }
                    sqls.Add(sql);
                }

                if (sqls.Count > 0 && !DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                {
                    LogSystem.Warn("Ghi so luong giuong cua bo phan bo that bai");
                    return false;
                }

                //Doi dich vu giuong theo hang ngoai khoa (B6 quy tac 8) kem tinh lai don gia
                if (!this.WriteProposedServices(lines, result))
                {
                    return false;
                }

                //Ghi dien giai len phan mo rong
                return this.WriteCalcNotes(lines, result);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        /// <summary>
        /// Ghi dich vu giuong moi khi doi hang ngoai khoa, kem tinh lai don gia
        /// theo co che tinh gia hien co (B6 quy tac 8)
        /// </summary>
        private bool WriteProposedServices(List<BedLine> lines, BedTempAllocateResult result)
        {
            List<BedLine> changed = lines
                .Where(o => o.ProposedServiceId.HasValue && o.ProposedServiceId.Value != o.CurrentServiceId && !o.IsPaid)
                .ToList();

            if (changed.Count == 0)
            {
                return true;
            }

            HIS_TREATMENT treatment = new MOS.MANAGER.HisTreatment.HisTreatmentGet(param)
                .GetById(changed[0].Source.TDL_TREATMENT_ID ?? 0);
            if (treatment == null)
            {
                result.AddWarning("Khong doc duoc ho so dieu tri de tinh lai don gia giuong");
                return false;
            }

            List<HIS_SERE_SERV> toUpdate = new List<HIS_SERE_SERV>();
            HisSereServSetPrice priceAdder = new HisSereServSetPrice(param, treatment, null, null);

            foreach (BedLine line in changed)
            {
                HIS_SERE_SERV sereServ = new HisSereServGet(param).GetById(line.SereServId);
                if (sereServ == null)
                {
                    continue;
                }

                sereServ.SERVICE_ID = line.ProposedServiceId.Value;

                //Cap nhat dong bo ma / ten dich vu, thong tin bao hiem theo dich vu moi
                HIS_SERVICE_REQ serviceReq = new MOS.MANAGER.HisServiceReq.HisServiceReqGet(param)
                    .GetById(sereServ.SERVICE_REQ_ID ?? 0);
                if (serviceReq != null)
                {
                    HisSereServUtil.SetTdl(sereServ, serviceReq);
                }

                if (!priceAdder.AddPrice(sereServ, sereServ.TDL_INTRUCTION_TIME, sereServ.TDL_EXECUTE_BRANCH_ID,
                    sereServ.TDL_REQUEST_ROOM_ID, sereServ.TDL_REQUEST_DEPARTMENT_ID, sereServ.TDL_EXECUTE_ROOM_ID))
                {
                    result.AddWarning(string.Format("Khong tinh lai duoc don gia cho dong giuong {0}", line.SereServId));
                    return false;
                }

                toUpdate.Add(sereServ);
            }

            if (toUpdate.Count > 0 && !DAOWorker.HisSereServDAO.UpdateList(toUpdate))
            {
                LogSystem.Warn("Doi dich vu giuong theo hang ngoai khoa that bai");
                return false;
            }

            return true;
        }

        /// <summary>
        /// Ghi dien giai theo nguyen tac co thi cap nhat, chua co thi tao moi (nguyen tac 7 muc B.3)
        /// </summary>
        private bool WriteCalcNotes(List<BedLine> lines, BedTempAllocateResult result)
        {
            foreach (BedLine line in lines)
            {
                if (line.IsPaid || string.IsNullOrWhiteSpace(line.CalcNote))
                {
                    continue;
                }

                string note = TruncateByByte(line.CalcNote, CALC_NOTE_MAX_BYTE);

                if (line.Ext == null)
                {
                    HIS_SERE_SERV_EXT ext = new HIS_SERE_SERV_EXT();
                    ext.SERE_SERV_ID = line.SereServId;
                    ext.BED_CALC_NOTE = note;
                    ext.TDL_TREATMENT_ID = line.Source.TDL_TREATMENT_ID;
                    ext.TDL_SERVICE_REQ_ID = line.Source.SERVICE_REQ_ID;

                    if (!this.hisSereServExtCreate.Create(ext))
                    {
                        result.AddWarning(string.Format("Khong ghi duoc dien giai cho dong dich vu {0}", line.SereServId));
                        return false;
                    }
                    line.Ext = ext;
                }
                else
                {
                    line.Ext.BED_CALC_NOTE = note;
                    if (!this.hisSereServExtUpdate.Update(line.Ext, false))
                    {
                        result.AddWarning(string.Format("Khong ghi duoc dien giai cho dong dich vu {0}", line.SereServId));
                        return false;
                    }
                }
            }

            return true;
        }

        /// <summary>
        /// Cat chuoi theo so BYTE (cot la VARCHAR2(n BYTE)), cat phan cuoi khi vuot
        /// </summary>
        private static string TruncateByByte(string value, int maxByte)
        {
            if (string.IsNullOrEmpty(value))
            {
                return value;
            }

            System.Text.Encoding encoding = System.Text.Encoding.UTF8;
            if (encoding.GetByteCount(value) <= maxByte)
            {
                return value;
            }

            int length = value.Length;
            while (length > 0 && encoding.GetByteCount(value.Substring(0, length)) > maxByte)
            {
                length--;
            }
            return value.Substring(0, length);
        }

        internal void RollbackData()
        {
            //Hoan tac theo thu tu NGUOC voi luc tao
            if (IsNotNull(this.examProcessor))
            {
                this.examProcessor.RollbackData();
            }
            if (IsNotNull(this.hisSereServExtCreate))
            {
                this.hisSereServExtCreate.RollbackData();
            }
            if (IsNotNull(this.hisSereServExtUpdate))
            {
                this.hisSereServExtUpdate.RollbackData();
            }
        }
    }
}
