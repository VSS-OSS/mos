using System;
using System.Collections.Generic;
using System.Linq;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryMessage;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisBed;
using MOS.MANAGER.HisTreatment;
using MOS.MANAGER.HisTreatmentBedRoom;
using MOS.SDO;

namespace MOS.MANAGER.HisBedLog.HeldBed
{
    internal class HisBedCapacityCheck : BusinessBase
    {
        internal HisBedCapacityCheck()
        {
        }

        internal HisBedCapacityCheck(CommonParam paramCheck)
            : base(paramCheck)
        {
        }

        internal bool IsValidHeldBedCapacity(HIS_BED_LOG bedLog, long treatmentId)
        {
            if (!HisServiceReqCFG.HOLD_BED_UNTIL_LEAVE || bedLog == null)
            {
                return true;
            }
            List<BedUsingRange> ranges = new List<BedUsingRange>
            {
                new BedUsingRange(bedLog.BED_ID, bedLog.START_TIME, bedLog.FINISH_TIME)
            };
            return IsValid(treatmentId, ranges, null);
        }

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
            return includeHeld ? new long?(1L) : ((long?)null);
        }

        private HIS_BED GetBedById(List<HIS_BED> beds, long bedId)
        {
            HIS_BED hIS_BED = beds?.FirstOrDefault((HIS_BED o) => o.ID == bedId);
            if (hIS_BED == null && HisBedCFG.DATA != null)
            {
                hIS_BED = HisBedCFG.DATA.FirstOrDefault((HIS_BED o) => o.ID == bedId);
            }
            if (hIS_BED == null)
            {
                hIS_BED = new HisBedGet().GetById(bedId);
            }
            return hIS_BED;
        }

        internal bool IsValid(long treatmentId, List<BedUsingRange> ranges, List<HIS_BED> beds)
        {
            bool result = true;
            try
            {
                if (!IsNotNullOrEmpty(ranges))
                {
                    return true;
                }
                bool hOLD_BED_UNTIL_LEAVE = HisServiceReqCFG.HOLD_BED_UNTIL_LEAVE;
                List<long> list = new List<long>();
                foreach (BedUsingRange range in ranges)
                {
                    HIS_BED bedById = GetBedById(beds, range.BedId);
                    if (GetCapacity(bedById, hOLD_BED_UNTIL_LEAVE).HasValue && !list.Contains(bedById.ID))
                    {
                        list.Add(bedById.ID);
                    }
                }
                if (!IsNotNullOrEmpty(list))
                {
                    return true;
                }
                long value = ranges.Min((BedUsingRange o) => o.StartTime);
                HisBedLogFilterQuery hisBedLogFilterQuery = new HisBedLogFilterQuery();
                hisBedLogFilterQuery.BED_IDs = list;
                hisBedLogFilterQuery.FINISH_TIME_FROM__OR__NULL = value;
                List<HIS_BED_LOG> list2 = new HisBedLogGet(base.param).Get(hisBedLogFilterQuery);
                if (base.param.HasException)
                {
                    LogSystem.Warn("HisBedCapacityCheck => khong doc duoc HIS_BED_LOG, khong cho luu.");
                    return false;
                }
                list2 = list2 ?? new List<HIS_BED_LOG>();
                List<HIS_TREATMENT_BED_ROOM> list3 = new List<HIS_TREATMENT_BED_ROOM>();
                if (IsNotNullOrEmpty(list2))
                {
                    HisTreatmentBedRoomFilterQuery hisTreatmentBedRoomFilterQuery = new HisTreatmentBedRoomFilterQuery();
                    hisTreatmentBedRoomFilterQuery.IDs = list2.Select((HIS_BED_LOG o) => o.TREATMENT_BED_ROOM_ID).Distinct().ToList();
                    list3 = new HisTreatmentBedRoomGet(base.param).Get(hisTreatmentBedRoomFilterQuery);
                    if (base.param.HasException || !IsNotNullOrEmpty(list3))
                    {
                        LogSystem.Warn("HisBedCapacityCheck => khong doc duoc HIS_TREATMENT_BED_ROOM cua cac ban ghi nam giuong, khong cho luu.");
                        return false;
                    }
                }
                List<HisBedHeldSDO> list4 = new List<HisBedHeldSDO>();
                if (hOLD_BED_UNTIL_LEAVE)
                {
                    list4 = new HisBedHeldGet(base.param).Get(list, null);
                    if (list4 == null || base.param.HasException)
                    {
                        LogSystem.Warn("HisBedCapacityCheck => khong doc duoc nguoi dang giu giuong, khong cho luu.");
                        return false;
                    }
                }
                List<long> collection = (from o in list3.Select((HIS_TREATMENT_BED_ROOM o) => o.TREATMENT_ID).Concat(list4.Select((HisBedHeldSDO o) => o.TreatmentId))
                    where o != treatmentId
                    select o).Distinct().ToList();
                List<long> list5 = new List<long>(collection);
                list5.Add(treatmentId);
                List<HIS_TREATMENT> treatments = new HisTreatmentGet().GetByIds(list5);
                HIS_TREATMENT currentTreatment = ((treatments != null) ? treatments.FirstOrDefault((HIS_TREATMENT o) => o.ID == treatmentId) : null);
                Func<long, bool> func = delegate(long otherTreatmentId)
                {
                    if (currentTreatment == null || treatments == null)
                    {
                        return false;
                    }
                    HIS_TREATMENT hIS_TREATMENT2 = treatments.FirstOrDefault((HIS_TREATMENT o) => o.ID == otherTreatmentId);
                    return hIS_TREATMENT2 != null && hIS_TREATMENT2.PATIENT_ID == currentTreatment.PATIENT_ID;
                };
                foreach (BedUsingRange range2 in ranges)
                {
                    HIS_BED bedById2 = GetBedById(beds, range2.BedId);
                    long? capacity = GetCapacity(bedById2, hOLD_BED_UNTIL_LEAVE);
                    if (!capacity.HasValue)
                    {
                        continue;
                    }
                    List<long> list6 = new List<long>();
                    List<string> list7 = new List<string>();
                    foreach (HIS_BED_LOG bedLog in list2)
                    {
                        if (bedLog.BED_ID != bedById2.ID || (range2.FinishTime.HasValue && bedLog.START_TIME >= range2.FinishTime.Value) || (bedLog.FINISH_TIME.HasValue && bedLog.FINISH_TIME.Value <= range2.StartTime))
                        {
                            continue;
                        }
                        HIS_TREATMENT_BED_ROOM treatmentBedRoom = list3.FirstOrDefault((HIS_TREATMENT_BED_ROOM o) => o.ID == bedLog.TREATMENT_BED_ROOM_ID);
                        if (treatmentBedRoom == null)
                        {
                            LogSystem.Warn("HisBedCapacityCheck => khong tra cuu duoc ban ghi vao buong cua ban ghi nam giuong, khong cho luu. TREATMENT_BED_ROOM_ID: " + bedLog.TREATMENT_BED_ROOM_ID);
                            return false;
                        }
                        if (treatmentBedRoom.TREATMENT_ID != treatmentId && !list6.Contains(treatmentBedRoom.TREATMENT_ID) && !func(treatmentBedRoom.TREATMENT_ID))
                        {
                            list6.Add(treatmentBedRoom.TREATMENT_ID);
                            HIS_TREATMENT hIS_TREATMENT = ((treatments != null) ? treatments.FirstOrDefault((HIS_TREATMENT o) => o.ID == treatmentBedRoom.TREATMENT_ID) : null);
                            if (hIS_TREATMENT != null && !string.IsNullOrWhiteSpace(hIS_TREATMENT.TDL_PATIENT_NAME) && !list7.Contains(hIS_TREATMENT.TDL_PATIENT_NAME))
                            {
                                list7.Add(hIS_TREATMENT.TDL_PATIENT_NAME);
                            }
                        }
                    }
                    foreach (HisBedHeldSDO item in list4)
                    {
                        if (item.BedId == bedById2.ID && item.TreatmentId != treatmentId && !list6.Contains(item.TreatmentId) && !func(item.TreatmentId) && (!range2.FinishTime.HasValue || range2.FinishTime.Value > item.StartTime))
                        {
                            list6.Add(item.TreatmentId);
                            if (!string.IsNullOrWhiteSpace(item.PatientName) && !list7.Contains(item.PatientName))
                            {
                                list7.Add(item.PatientName);
                            }
                        }
                    }
                    long num = list6.Count;
                    if (num + 1 <= capacity.Value)
                    {
                        continue;
                    }
                    string text = string.Join(",", list7);
                    MessageUtil.SetMessage(base.param, Message.Enum.HisServiceReq_GiuongDaDuSoNguoiNamToiDa, bedById2.BED_NAME, num.ToString(), capacity.Value.ToString(), text);
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = false;
                base.param.HasException = true;
            }
            return result;
        }
    }
}
