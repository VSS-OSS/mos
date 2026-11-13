using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisHemodialysisSchedule
{
    public partial class HisHemodialysisScheduleManager : BusinessBase
    {
        /// <summary>
        /// R6 - key chong trung slot: PATIENT_ID + SCHEDULE_DATE + KIDNEY_SHIFT.
        /// (Dong bo voi unique index HIS_HEMODIALYSIS_SCHED_INDEX1.)
        /// </summary>
        private static string SlotKey(long? patientId, long? scheduleDate, long? kidneyShift)
        {
            return string.Format("{0}_{1}_{2}", patientId ?? 0, scheduleDate ?? 0, kidneyShift ?? 0);
        }

        /// <summary>
        /// Tao nhieu slot 1 lan (R5 "Dua vao lich"). Skip BN da co slot trung (R6),
        /// tra ve so them moi + so bi skip.
        /// </summary>
        [Logger]
        public ApiResultObject<HisHemodialysisScheduleSaveResultSDO> CreateList(List<HIS_HEMODIALYSIS_SCHEDULE> listData)
        {
            ApiResultObject<HisHemodialysisScheduleSaveResultSDO> result = new ApiResultObject<HisHemodialysisScheduleSaveResultSDO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNullOrEmpty(listData);
                if (valid)
                {
                    List<long> scheduleDates = listData.Where(o => o.SCHEDULE_DATE.HasValue)
                        .Select(o => o.SCHEDULE_DATE.Value).Distinct().ToList();

                    List<HIS_HEMODIALYSIS_SCHEDULE> existed = new HisHemodialysisScheduleGet(param).GetActiveByScheduleDates(scheduleDates);
                    HashSet<string> seenKeys = new HashSet<string>(
                        (existed ?? new List<HIS_HEMODIALYSIS_SCHEDULE>())
                            .Select(o => SlotKey(o.PATIENT_ID, o.SCHEDULE_DATE, o.KIDNEY_SHIFT)));

                    List<HIS_HEMODIALYSIS_SCHEDULE> toInsert = new List<HIS_HEMODIALYSIS_SCHEDULE>();
                    int skipped = 0;
                    foreach (var item in listData)
                    {
                        string key = SlotKey(item.PATIENT_ID, item.SCHEDULE_DATE, item.KIDNEY_SHIFT);
                        if (seenKeys.Contains(key)) // trung voi DB hoac trung trong cung lo gui len
                        {
                            skipped++;
                            continue;
                        }
                        seenKeys.Add(key);
                        toInsert.Add(item);
                    }

                    bool isSuccess = true;
                    if (IsNotNullOrEmpty(toInsert))
                    {
                        isSuccess = new HisHemodialysisScheduleCreate(param).CreateList(toInsert);
                    }

                    HisHemodialysisScheduleSaveResultSDO resultData = new HisHemodialysisScheduleSaveResultSDO
                    {
                        AddedCount = isSuccess ? toInsert.Count : 0,
                        SkippedCount = skipped,
                        AddedSchedules = isSuccess ? toInsert : null
                    };
                    result = this.PackResult(resultData, isSuccess);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        /// <summary>
        /// Sao chep lich (R6): copy toan bo slot (Phong, Ngay nguon) sang Ngay dich,
        /// skip BN trung. KHONG sinh y lenh.
        /// </summary>
        [Logger]
        public ApiResultObject<HisHemodialysisScheduleSaveResultSDO> CopySchedule(HisHemodialysisScheduleCopySDO data)
        {
            ApiResultObject<HisHemodialysisScheduleSaveResultSDO> result = new ApiResultObject<HisHemodialysisScheduleSaveResultSDO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                valid = valid && data.RoomId > 0 && data.SourceDate > 0 && data.TargetDate > 0;
                valid = valid && data.SourceDate != data.TargetDate; // nguon trung dich -> khong copy

                if (valid)
                {
                    List<HIS_HEMODIALYSIS_SCHEDULE> sourceSlots = new HisHemodialysisScheduleGet(param)
                        .GetActiveByRoomAndDate(data.RoomId, data.SourceDate);

                    List<HIS_HEMODIALYSIS_SCHEDULE> newSlots = new List<HIS_HEMODIALYSIS_SCHEDULE>();
                    if (IsNotNullOrEmpty(sourceSlots))
                    {
                        foreach (var s in sourceSlots)
                        {
                            newSlots.Add(new HIS_HEMODIALYSIS_SCHEDULE
                            {
                                TREATMENT_ID = s.TREATMENT_ID,
                                PATIENT_ID = s.PATIENT_ID,
                                ROOM_ID = s.ROOM_ID,
                                SCHEDULE_DATE = data.TargetDate,
                                KIDNEY_SHIFT = s.KIDNEY_SHIFT,
                                EXP_MEST_TEMPLATE_ID = s.EXP_MEST_TEMPLATE_ID,
                                MACHINE_ID = s.MACHINE_ID,
                                NOTE = s.NOTE
                            });
                        }
                    }

                    if (!IsNotNullOrEmpty(newSlots))
                    {
                        // Ngay nguon khong co slot nao -> tra ve ket qua rong (thanh cong, 0/0)
                        result = this.PackResult(new HisHemodialysisScheduleSaveResultSDO
                        {
                            AddedCount = 0,
                            SkippedCount = 0,
                            AddedSchedules = new List<HIS_HEMODIALYSIS_SCHEDULE>()
                        }, true);
                    }
                    else
                    {
                        // Dung lai CreateList de check trung R6 (theo ngay dich) + insert phan con lai
                        result = this.CreateList(newSlots);
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }
    }
}
