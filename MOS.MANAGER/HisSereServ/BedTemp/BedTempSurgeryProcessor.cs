using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisBedBsty;
using MOS.MANAGER.HisPtttGroup;
using MOS.MANAGER.HisSereServPttt;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisSereServ.BedTemp
{
    /// <summary>
    /// Mot cuoc phau thuat da co gio ket thuc thuc hien
    /// </summary>
    class BedSurgery
    {
        internal long SereServId { get; set; }

        /// <summary>
        /// Gio ket thuc thuc hien (HIS_SERE_SERV_EXT.END_TIME)
        /// </summary>
        internal long EndTime { get; set; }

        /// <summary>
        /// Phan loai phau thuat thu thuat (HIS_SERE_SERV_PTTT.PTTT_GROUP_ID)
        /// </summary>
        internal long PtttGroupId { get; set; }

        internal string PtttGroupName { get; set; }

        /// <summary>
        /// Thu tu xep hang theo danh muc nhom PTTT (HIS_PTTT_GROUP.NUM_ORDER).
        /// Cang nho = hang cang cao (Dac biet -> Loai I -> Loai II -> Loai III)
        /// </summary>
        internal long RankOrder { get; set; }
    }

    /// <summary>
    /// Buoc 6 - Giuong ngoai khoa (muc B.3.0.8).
    /// Chi chay khi cau hinh BED_TEMP_SURGERY_DEPARTMENT_CODES khong rong
    /// va ho so co it nhat mot dich vu phau thuat da co gio ket thuc thuc hien
    /// </summary>
    class BedTempSurgeryProcessor : BusinessBase
    {
        /// <summary>
        /// So ngay toi da giua 2 cuoc phau thuat de giu hang hien hanh (quy tac 6)
        /// </summary>
        private const int KEEP_RANK_DAYS = 10;

        internal BedTempSurgeryProcessor()
            : base()
        {
        }

        internal BedTempSurgeryProcessor(CommonParam param)
            : base(param)
        {
        }

        /// <summary>
        /// Ap hang giuong ngoai khoa vao cac dong giuong (quy tac 4-11).
        /// Tra ve true neu xu ly xong (ke ca truong hop khong co gi de lam)
        /// </summary>
        internal bool Run(HIS_TREATMENT treatment, List<BedLine> lines,
            List<BedDepartmentSegment> segments, BedTempAllocateResult result)
        {
            try
            {
                //Cau hinh khoa gay me hoi suc rong -> khong ap dung nhom quy tac giuong ngoai khoa
                List<string> surgeryCodes = HisSereServCFG.BED_TEMP_SURGERY_DEPARTMENT_CODES;
                if (surgeryCodes == null || surgeryCodes.Count == 0)
                {
                    return true;
                }

                List<BedSurgery> surgeries = this.LoadSurgeries(treatment.ID);
                if (surgeries.Count == 0)
                {
                    //Khong co cuoc phau thuat nao da ket thuc -> khong ap dung
                    return true;
                }

                //Quy tac 1-3: moc tinh giuong tai khoa gay me hoi suc
                this.ApplySurgeryDepartmentBoundary(segments, surgeries, result);

                //Quy tac 4-11: ap hang vao dong giuong
                this.ApplyRankToLines(lines, surgeries, result);

                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        /// <summary>
        /// Doc cac cuoc phau thuat da co gio ket thuc thuc hien, kem phan loai PTTT.
        /// Doc gop mot luot theo ho so (yeu cau hieu nang muc B.3)
        /// </summary>
        private List<BedSurgery> LoadSurgeries(long treatmentId)
        {
            List<BedSurgery> result = new List<BedSurgery>();

            //Cac dong dich vu phau thuat cua dot
            HisSereServFilterQuery ssFilter = new HisSereServFilterQuery();
            ssFilter.TREATMENT_ID = treatmentId;
            ssFilter.TDL_SERVICE_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__PT;

            List<HIS_SERE_SERV> surgerySereServs = new HisSereServGet(param).Get(ssFilter);
            if (!IsNotNullOrEmpty(surgerySereServs))
            {
                return result;
            }

            List<long> sereServIds = surgerySereServs.Select(o => o.ID).ToList();

            //Gio ket thuc thuc hien nam o phan mo rong dong dich vu
            List<HIS_SERE_SERV_EXT> exts = new MOS.MANAGER.HisSereServExt.HisSereServExtGet(param)
                .GetBySereServIds(sereServIds);

            //Phan loai PTTT cua tung dong
            List<HIS_SERE_SERV_PTTT> pttts = new HisSereServPtttGet(param).GetBySereServIds(sereServIds);

            //Danh muc nhom PTTT de xep hang theo NUM_ORDER
            List<HIS_PTTT_GROUP> groups = new HisPtttGroupGet(param).Get(new HisPtttGroupFilterQuery());

            foreach (HIS_SERE_SERV ss in surgerySereServs)
            {
                HIS_SERE_SERV_EXT ext = exts != null
                    ? exts.FirstOrDefault(o => o.SERE_SERV_ID == ss.ID && o.IS_DELETE != Constant.IS_TRUE)
                    : null;
                if (ext == null || !ext.END_TIME.HasValue)
                {
                    //Chua co gio ket thuc thuc hien -> khong tham gia quy tac giuong ngoai khoa
                    continue;
                }

                HIS_SERE_SERV_PTTT pttt = pttts != null
                    ? pttts.FirstOrDefault(o => o.SERE_SERV_ID == ss.ID)
                    : null;
                if (pttt == null || !pttt.PTTT_GROUP_ID.HasValue)
                {
                    continue;
                }

                HIS_PTTT_GROUP group = groups != null
                    ? groups.FirstOrDefault(o => o.ID == pttt.PTTT_GROUP_ID.Value)
                    : null;

                BedSurgery surgery = new BedSurgery();
                surgery.SereServId = ss.ID;
                surgery.EndTime = ext.END_TIME.Value;
                surgery.PtttGroupId = pttt.PTTT_GROUP_ID.Value;
                surgery.PtttGroupName = group != null ? group.PTTT_GROUP_NAME : null;
                //NUM_ORDER cang nho = hang cang cao; khong co thi xep cuoi
                surgery.RankOrder = group != null && group.NUM_ORDER.HasValue ? group.NUM_ORDER.Value : long.MaxValue;

                result.Add(surgery);
            }

            return result.OrderBy(o => o.EndTime).ToList();
        }

        /// <summary>
        /// Quy tac 1-3: tien giuong tai khoa gay me hoi suc tinh tu gio ket thuc phau thuat.
        /// Phan tu gio vao khoa den gio ket thuc phau thuat duoc cong vao doan khoa ngay truoc
        /// </summary>
        private void ApplySurgeryDepartmentBoundary(List<BedDepartmentSegment> segments,
            List<BedSurgery> surgeries, BedTempAllocateResult result)
        {
            if (segments == null || segments.Count == 0)
            {
                return;
            }

            foreach (BedDepartmentSegment segment in segments.Where(o => o.IsSurgeryDepartment).ToList())
            {
                //Cuoc phau thuat ket thuc trong doan khoa nay; nhieu cuoc -> lay cuoc ket thuc som nhat
                BedSurgery surgery = surgeries
                    .Where(o => o.EndTime >= segment.FromTime && o.EndTime <= segment.ToTime)
                    .OrderBy(o => o.EndTime)
                    .FirstOrDefault();

                if (surgery == null)
                {
                    //Quy tac 2: khong tim thay cuoc phau thuat nao ket thuc trong doan -> tinh nhu khoa thuong
                    result.AddWarning(string.Format(
                        "Khoa gay me hoi suc {0} khong co cuoc phau thuat nao ket thuc trong khoang nam - tinh nhu khoa thuong",
                        segment.DepartmentName));
                    continue;
                }

                int index = segments.IndexOf(segment);
                if (index <= 0)
                {
                    //Quy tac 3: khoa gay me hoi suc la khoa dau tien cua dot, khong co khoa truoc de cong.
                    //DIEM BIEN BAN KHONG NEU - cho vien xac nhan: tinh cho chinh khoa do nhu khoa thuong
                    result.AddWarning(string.Format(
                        "Khoa gay me hoi suc {0} la khoa dau tien cua dot - tinh nhu khoa thuong",
                        segment.DepartmentName));
                    continue;
                }

                //Keo dai gio ket thuc cua khoa truoc den gio ket thuc phau thuat,
                //va day gio bat dau cua khoa gay me hoi suc len
                BedDepartmentSegment previous = segments[index - 1];
                if (surgery.EndTime > segment.FromTime && surgery.EndTime <= segment.ToTime)
                {
                    previous.ToTime = surgery.EndTime;
                    segment.FromTime = surgery.EndTime;
                }
            }
        }

        /// <summary>
        /// Quy tac 4-11: xac dinh hang hien hanh theo thoi gian va ap vao dong giuong
        /// </summary>
        private void ApplyRankToLines(List<BedLine> lines, List<BedSurgery> surgeries, BedTempAllocateResult result)
        {
            if (lines == null || lines.Count == 0)
            {
                return;
            }

            //Doc gop dich vu giuong duoc phep cua cac giuong trong dot - mot luot truy van
            List<long> bedIds = lines.Where(o => o.BedId.HasValue).Select(o => o.BedId.Value).Distinct().ToList();
            List<HIS_BED_BSTY> bedBsties = this.LoadBedBsties(bedIds);

            foreach (BedLine line in lines)
            {
                //Chi ap tu gio ket thuc phau thuat tro di
                long lineTime = line.StartTime ?? line.Source.TDL_INTRUCTION_TIME;

                BedSurgery current = this.GetCurrentRank(surgeries, lineTime);
                if (current == null)
                {
                    continue;
                }

                //Quy tac 8: tim dich vu giuong co Phan loai PTTT ap dung = hang hien hanh
                V_HIS_SERVICE proposed = this.FindBedServiceByRank(line, current.PtttGroupId, bedBsties);
                if (proposed == null)
                {
                    //Quy tac 9: giuong khong co dich vu tuong ung -> giu dich vu cu + canh bao
                    result.AddWarning(string.Format(
                        "Giuong {0} chua khai bao dich vu giuong ngoai khoa hang {1}",
                        line.BedName, current.PtttGroupName));
                    continue;
                }

                if (proposed.ID == line.CurrentServiceId)
                {
                    //Dang dung dung dich vu roi
                    continue;
                }

                //Dieu kien duoc phep doi dich vu giuong
                if (!this.CanChangeService(line, result))
                {
                    continue;
                }

                line.ProposedServiceId = proposed.ID;
                line.ProposedServiceName = proposed.SERVICE_NAME;

                string note = string.Format("Giuong ngoai khoa {0} tu {1}",
                    current.PtttGroupName,
                    Inventec.Common.DateTime.Convert.TimeNumberToTimeStringWithoutSecond(current.EndTime));
                line.CalcNote = string.IsNullOrWhiteSpace(line.CalcNote) ? note : line.CalcNote + ". " + note;
            }
        }

        /// <summary>
        /// Quy tac 4-7: hang hien hanh tai mot thoi diem.
        /// Ke tu gio ket thuc mot cuoc phau thuat, hang = phan loai cua cuoc do.
        /// Cuoc tiep theo trong vong 10 ngay: hang cao hon -> doi; hang thap hon hoac bang -> giu hang hien hanh.
        /// Cuoc sau 10 ngay -> hang = hang cua cuoc moi
        /// (DIEM BIEN BAN KHONG NEU o quy tac 7 - cho vien xac nhan)
        /// </summary>
        private BedSurgery GetCurrentRank(List<BedSurgery> surgeries, long time)
        {
            //Cac cuoc da ket thuc truoc thoi diem dang xet
            List<BedSurgery> passed = surgeries.Where(o => o.EndTime <= time).OrderBy(o => o.EndTime).ToList();
            if (passed.Count == 0)
            {
                return null;
            }

            BedSurgery current = passed[0];

            for (int i = 1; i < passed.Count; i++)
            {
                BedSurgery next = passed[i];

                DateTime? currentEnd = BedTempCalculator.ToMinute(current.EndTime);
                DateTime? nextEnd = BedTempCalculator.ToMinute(next.EndTime);
                if (!currentEnd.HasValue || !nextEnd.HasValue)
                {
                    continue;
                }

                double days = (nextEnd.Value - currentEnd.Value).TotalDays;

                if (days > KEEP_RANK_DAYS)
                {
                    //Quy tac 7: sau 10 ngay -> lay hang cua cuoc moi
                    current = next;
                }
                else if (next.RankOrder < current.RankOrder)
                {
                    //Quy tac 6: trong 10 ngay, hang cao hon -> doi sang hang cao hon
                    current = next;
                }
                //Hang thap hon hoac bang -> giu hang hien hanh
            }

            //Quy tac 5: nhieu cuoc cung thoi diem -> lay hang cao nhat
            List<BedSurgery> sameTime = passed.Where(o => o.EndTime == current.EndTime).ToList();
            if (sameTime.Count > 1)
            {
                current = sameTime.OrderBy(o => o.RankOrder).First();
            }

            return current;
        }

        /// <summary>
        /// Quy tac 8, 10: tim dich vu giuong duoc phep dung tren giuong do
        /// co Phan loai PTTT ap dung = hang hien hanh.
        /// Nhieu dich vu cung hang -> chon dich vu co gia cao nhat
        /// </summary>
        private V_HIS_SERVICE FindBedServiceByRank(BedLine line, long ptttGroupId, List<HIS_BED_BSTY> bedBsties)
        {
            if (!line.BedId.HasValue || HisServiceCFG.DATA_VIEW == null)
            {
                return null;
            }

            //Cac dich vu giuong duoc khai bao cho giuong nay
            List<long> allowedServiceIds = bedBsties != null
                ? bedBsties.Where(o => o.BED_ID == line.BedId.Value).Select(o => o.BED_SERVICE_TYPE_ID).ToList()
                : new List<long>();

            if (allowedServiceIds.Count == 0)
            {
                return null;
            }

            List<V_HIS_SERVICE> candidates = HisServiceCFG.DATA_VIEW
                .Where(o => allowedServiceIds.Contains(o.ID) && o.BED_PTTT_GROUP_ID == ptttGroupId)
                .ToList();

            if (candidates.Count == 0)
            {
                return null;
            }

            //Quy tac 10: nhieu dich vu cung hang -> chon dich vu co gia cao nhat cho doi tuong cua dong.
            //Danh muc dich vu (V_HIS_SERVICE) KHONG chua don gia - gia nam o chinh sach gia theo doi tuong,
            //nen chon theo don gia phai tra cuu ServicePaty cho tung ung vien.
            //Chua co du lieu doi tuong o day nen tam chon theo thu tu danh muc;
            //thuc te moi giuong thuong chi khai bao mot dich vu cho moi hang
            if (candidates.Count > 1)
            {
                LogSystem.Warn(string.Format(
                    "Giuong {0} khai bao {1} dich vu giuong cung hang PTTT {2} - chon theo thu tu danh muc",
                    line.BedName, candidates.Count, ptttGroupId));
            }

            return candidates.OrderBy(o => o.NUM_ORDER ?? long.MaxValue).ThenBy(o => o.ID).FirstOrDefault();
        }

        /// <summary>
        /// Dieu kien duoc phep doi dich vu giuong - phai thoa tat ca,
        /// neu khong thi giu nguyen dich vu cu va ghi canh bao neu ly do
        /// </summary>
        private bool CanChangeService(BedLine line, BedTempAllocateResult result)
        {
            if (line.IsPaid)
            {
                result.AddWarning(string.Format(
                    "Dong giuong {0} da thanh toan - khong doi duoc dich vu giuong theo hang phau thuat",
                    line.Source.TDL_SERVICE_REQ_CODE));
                return false;
            }

            if (line.Source.HEIN_APPROVAL_ID.HasValue)
            {
                result.AddWarning(string.Format(
                    "Dong giuong {0} da duyet bao hiem - khong doi duoc dich vu giuong theo hang phau thuat",
                    line.Source.TDL_SERVICE_REQ_CODE));
                return false;
            }

            return true;
        }

        /// <summary>
        /// Doc gop dich vu giuong duoc phep cua cac giuong - mot luot truy van cho ca dot
        /// </summary>
        private List<HIS_BED_BSTY> LoadBedBsties(List<long> bedIds)
        {
            if (bedIds == null || bedIds.Count == 0)
            {
                return new List<HIS_BED_BSTY>();
            }

            HisBedBstyFilterQuery filter = new HisBedBstyFilterQuery();
            filter.BED_IDs = bedIds;

            List<HIS_BED_BSTY> result = new HisBedBstyGet(param).Get(filter);
            return result ?? new List<HIS_BED_BSTY>();
        }
    }
}
