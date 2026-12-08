using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisTreatment;
using MOS.MANAGER.HisTreatmentBedRoom;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisBedLog.HeldBed
{
    /// <summary>
    /// Khoang thoi gian nam giuong can kiem tra
    /// </summary>
    class BedUsingRange
    {
        internal long BedId { get; set; }
        internal long StartTime { get; set; }
        internal long? FinishTime { get; set; }

        internal BedUsingRange(long bedId, long startTime, long? finishTime)
        {
            this.BedId = bedId;
            this.StartTime = startTime;
            this.FinishTime = finishTime;
        }
    }

    /// <summary>
    /// Kiem tra giuong da du so nguoi nam toi da (khoa 01412).
    ///  - Khoa = 1: chi kiem giuong da khai bao MAX_CAPACITY, dem nguoi co ban ghi nam giuong giao khoang thoi gian.
    ///  - Khoa = 2 (viec 63227): them nguoi dang giu giuong (HisBedHeldGet); giuong chua khai bao MAX_CAPACITY
    ///    coi la toi da 1 nguoi.
    /// Dem theo ho so (TREATMENT_ID), khong tinh chinh ho so dang thao tac.
    /// </summary>
    class HisBedCapacityCheck : BusinessBase
    {
        internal HisBedCapacityCheck()
            : base()
        {
        }

        internal HisBedCapacityCheck(CommonParam paramCheck)
            : base(paramCheck)
        {
        }

        /// <summary>
        /// Dung cho cac duong goi tao/sua ban ghi nam giuong (Lich su giuong, Gan giuong, vao buong, tiep nhan chuyen khoa,
        /// tiep nhan dieu tri ket hop). Chi kiem khi khoa 01412 = 2, khoa khac giu nguyen nhu cu.
        /// </summary>
        internal bool IsValidHeldBedCapacity(HIS_BED_LOG bedLog, long treatmentId)
        {
            if (!HisServiceReqCFG.HOLD_BED_UNTIL_LEAVE || bedLog == null)
            {
                return true;
            }
            List<BedUsingRange> ranges = new List<BedUsingRange>() { new BedUsingRange(bedLog.BED_ID, bedLog.START_TIME, bedLog.FINISH_TIME) };
            return this.IsValid(treatmentId, ranges, null);
        }

        /// <summary>
        /// Suc chua cua giuong. Null = khong kiem.
        /// </summary>
        private long? GetCapacity(HIS_BED bed, bool includeHeld)
        {
            if (bed == null)
            {
                return null;
            }
            if (bed.MAX_CAPACITY.HasValue)
            {
                return bed.MAX_CAPACITY.Value;
            }
            return includeHeld ? (long?)1 : null;
        }

        private HIS_BED GetBedById(List<HIS_BED> beds, long bedId)
        {
            HIS_BED bed = beds != null ? beds.FirstOrDefault(o => o.ID == bedId) : null;
            if (bed == null && HisBedCFG.DATA != null)
            {
                bed = HisBedCFG.DATA.FirstOrDefault(o => o.ID == bedId);
            }
            if (bed == null)
            {
                bed = new MOS.MANAGER.HisBed.HisBedGet().GetById(bedId);
            }
            return bed;
        }

        /// <summary>
        /// Kiem tra so nguoi nam toi da cho cac khoang nam giuong cua mot ho so
        /// </summary>
        /// <param name="treatmentId">Ho so dang thao tac, khong tinh la nguoi chiem cho</param>
        /// <param name="ranges">Cac khoang nam giuong can kiem tra</param>
        /// <param name="beds">Danh sach giuong da lay san (co the null)</param>
        /// <returns></returns>
        internal bool IsValid(long treatmentId, List<BedUsingRange> ranges, List<HIS_BED> beds)
        {
            bool valid = true;
            try
            {
                if (!IsNotNullOrEmpty(ranges))
                {
                    return true;
                }

                bool includeHeld = HisServiceReqCFG.HOLD_BED_UNTIL_LEAVE;

                List<long> checkBedIds = new List<long>();
                foreach (BedUsingRange range in ranges)
                {
                    HIS_BED bed = this.GetBedById(beds, range.BedId);
                    if (this.GetCapacity(bed, includeHeld).HasValue && !checkBedIds.Contains(bed.ID))
                    {
                        checkBedIds.Add(bed.ID);
                    }
                }
                if (!IsNotNullOrEmpty(checkBedIds))
                {
                    return true;
                }

                //Lay mot lan cho tat ca giuong. Ban ghi ket thuc truoc khoang som nhat thi khong the giao, bo bot.
                long minStartTime = ranges.Min(o => o.StartTime);
                HisBedLogFilterQuery bedLogFilter = new HisBedLogFilterQuery();
                bedLogFilter.BED_IDs = checkBedIds;
                bedLogFilter.FINISH_TIME_FROM__OR__NULL = minStartTime;
                List<HIS_BED_LOG> bedLogs = new HisBedLogGet(param).Get(bedLogFilter);
                //Tang DAO tra ve danh sach rong ca khi truy van loi, phai phan biet "khong co ai nam" voi
                //"khong doc duoc du lieu". Day la buoc kiem tra an toan nen loi truy van phai chan.
                if (param.HasException)
                {
                    LogSystem.Warn("HisBedCapacityCheck => khong doc duoc HIS_BED_LOG, khong cho luu.");
                    return false;
                }
                bedLogs = bedLogs ?? new List<HIS_BED_LOG>();

                List<HIS_TREATMENT_BED_ROOM> treatmentBedRooms = new List<HIS_TREATMENT_BED_ROOM>();
                if (IsNotNullOrEmpty(bedLogs))
                {
                    HisTreatmentBedRoomFilterQuery treatmentBedRoomFilter = new HisTreatmentBedRoomFilterQuery();
                    treatmentBedRoomFilter.IDs = bedLogs.Select(o => o.TREATMENT_BED_ROOM_ID).Distinct().ToList();
                    treatmentBedRooms = new HisTreatmentBedRoomGet(param).Get(treatmentBedRoomFilter);
                    //Da co ban ghi nam giuong thi bat buoc phai co ban ghi vao buong tuong ung.
                    //Lay ve rong nghia la truy van loi chu khong phai giuong dang trong.
                    if (param.HasException || !IsNotNullOrEmpty(treatmentBedRooms))
                    {
                        LogSystem.Warn("HisBedCapacityCheck => khong doc duoc HIS_TREATMENT_BED_ROOM cua cac ban ghi nam giuong, khong cho luu.");
                        return false;
                    }
                }

                List<HisBedHeldSDO> helds = new List<HisBedHeldSDO>();
                if (includeHeld)
                {
                    helds = new HisBedHeldGet(param).Get(checkBedIds, null);
                    if (helds == null || param.HasException)
                    {
                        LogSystem.Warn("HisBedCapacityCheck => khong doc duoc nguoi dang giu giuong, khong cho luu.");
                        return false;
                    }
                }

                //Lay ho so (ten nguoi benh, ma nguoi benh) mot lan. Khong lay duoc thi van chan, chi de rong phan ten.
                List<long> otherTreatmentIds = treatmentBedRooms.Select(o => o.TREATMENT_ID)
                    .Concat(helds.Select(o => o.TreatmentId))
                    .Where(o => o != treatmentId).Distinct().ToList();
                List<long> loadTreatmentIds = new List<long>(otherTreatmentIds);
                loadTreatmentIds.Add(treatmentId);
                List<HIS_TREATMENT> treatments = new HisTreatmentGet().GetByIds(loadTreatmentIds);
                HIS_TREATMENT currentTreatment = treatments != null ? treatments.FirstOrDefault(o => o.ID == treatmentId) : null;

                //Cung mot nguoi benh (ho so khac cua chinh nguoi benh, vd ho so cu vua ket thuc khi tao ho so moi) khong tinh
                //la nguoi chiem cho cua chinh minh
                Func<long, bool> isSamePatient = otherTreatmentId =>
                {
                    if (currentTreatment == null || treatments == null)
                    {
                        return false;
                    }
                    HIS_TREATMENT other = treatments.FirstOrDefault(o => o.ID == otherTreatmentId);
                    return other != null && other.PATIENT_ID == currentTreatment.PATIENT_ID;
                };

                foreach (BedUsingRange range in ranges)
                {
                    HIS_BED bed = this.GetBedById(beds, range.BedId);
                    long? capacity = this.GetCapacity(bed, includeHeld);
                    if (!capacity.HasValue)
                    {
                        continue;
                    }

                    //Dem theo DAU NGUOI chu khong theo so ban ghi: mot nguoi nam ngat quang hoac sua so luong nam ghep
                    //se sinh nhieu ban ghi cung giao khoang
                    List<long> countedTreatmentIds = new List<long>();
                    List<string> patientNames = new List<string>();

                    foreach (HIS_BED_LOG bedLog in bedLogs)
                    {
                        if (bedLog.BED_ID != bed.ID)
                        {
                            continue;
                        }
                        //Hai khoang chi cham nhau o mot moc (ban ghi nay ket thuc dung luc ban ghi kia bat dau, vd ban giao
                        //giuong cung phut) thi khong tinh la nam cung luc, giong cach cac man hinh dem nguoi dang nam
                        if (range.FinishTime.HasValue && bedLog.START_TIME >= range.FinishTime.Value)
                        {
                            continue;
                        }
                        if (bedLog.FINISH_TIME.HasValue && bedLog.FINISH_TIME.Value <= range.StartTime)
                        {
                            continue;
                        }

                        HIS_TREATMENT_BED_ROOM treatmentBedRoom = treatmentBedRooms.FirstOrDefault(o => o.ID == bedLog.TREATMENT_BED_ROOM_ID);
                        if (treatmentBedRoom == null)
                        {
                            LogSystem.Warn("HisBedCapacityCheck => khong tra cuu duoc ban ghi vao buong cua ban ghi nam giuong, khong cho luu. TREATMENT_BED_ROOM_ID: " + bedLog.TREATMENT_BED_ROOM_ID);
                            return false;
                        }
                        if (treatmentBedRoom.TREATMENT_ID == treatmentId || countedTreatmentIds.Contains(treatmentBedRoom.TREATMENT_ID)
                            || isSamePatient(treatmentBedRoom.TREATMENT_ID))
                        {
                            continue;
                        }
                        countedTreatmentIds.Add(treatmentBedRoom.TREATMENT_ID);

                        HIS_TREATMENT treatment = treatments != null ? treatments.FirstOrDefault(o => o.ID == treatmentBedRoom.TREATMENT_ID) : null;
                        if (treatment != null && !String.IsNullOrWhiteSpace(treatment.TDL_PATIENT_NAME) && !patientNames.Contains(treatment.TDL_PATIENT_NAME))
                        {
                            patientNames.Add(treatment.TDL_PATIENT_NAME);
                        }
                    }

                    //Nguoi dang giu giuong: tinh tu START_TIME cua ban ghi gan nhat toi khi roi buong/chuyen khoa/ra vien
                    foreach (HisBedHeldSDO held in helds)
                    {
                        if (held.BedId != bed.ID || held.TreatmentId == treatmentId || countedTreatmentIds.Contains(held.TreatmentId)
                            || isSamePatient(held.TreatmentId))
                        {
                            continue;
                        }
                        if (range.FinishTime.HasValue && range.FinishTime.Value <= held.StartTime)
                        {
                            continue;
                        }
                        countedTreatmentIds.Add(held.TreatmentId);
                        if (!String.IsNullOrWhiteSpace(held.PatientName) && !patientNames.Contains(held.PatientName))
                        {
                            patientNames.Add(held.PatientName);
                        }
                    }

                    long usingCount = countedTreatmentIds.Count;
                    if (usingCount + 1 > capacity.Value)
                    {
                        string patientNameStr = string.Join(",", patientNames);
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_GiuongDaDuSoNguoiNamToiDa, bed.BED_NAME, usingCount.ToString(), capacity.Value.ToString(), patientNameStr);
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }
    }
}
