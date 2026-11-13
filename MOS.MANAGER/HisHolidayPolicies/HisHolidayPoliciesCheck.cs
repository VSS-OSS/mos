using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisHolidayPolicies
{
    partial class HisHolidayPoliciesCheck : BusinessBase
    {
        internal HisHolidayPoliciesCheck()
            : base()
        {

        }

        internal HisHolidayPoliciesCheck(CommonParam paramCheck)
            : base(paramCheck) 
        {

        }

        internal bool VerifyRequireField(HIS_HOLIDAY_POLICIES data)
        {
            bool valid = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                LogSystem.Warn(ex);
                valid = false;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }
        
        /// <summary>
        /// Kiem tra su ton tai cua id
        /// </summary>
        /// <param name="id"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        internal bool VerifyId(long id)
        {
            bool valid = true;
            try
            {
                if (new HisHolidayPoliciesGet().GetById(id) == null)
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.KXDDDuLieuCanXuLy);
                    Logging("Id invalid." + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => id), id), LogType.Error);
                    valid = false;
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
        
        /// <summary>
        /// Kiem tra su ton tai cua id dong thoi lay ve du lieu
        /// </summary>
        /// <param name="id"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        internal bool VerifyId(long id, ref HIS_HOLIDAY_POLICIES data)
        {
            bool valid = true;
            try
            {
                data = new HisHolidayPoliciesGet().GetById(id);
                if (data == null)
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.KXDDDuLieuCanXuLy);
                    Logging("Id invalid." + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => id), id), LogType.Error);
                    valid = false;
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
        
        /// <summary>
        /// Kiem tra su ton tai cua danh sach cac id
        /// </summary>
        /// <param name="id"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        internal bool VerifyIds(List<long> listId)
        {
            bool valid = true;
            try
            {
                if (listId != null && listId.Count > 0)
                {
                    HisHolidayPoliciesFilterQuery filter = new HisHolidayPoliciesFilterQuery();
                    filter.IDs = listId;
                    List<HIS_HOLIDAY_POLICIES> listData = new HisHolidayPoliciesGet().Get(filter);
                    if (listData == null || listId.Count != listData.Count)
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.KXDDDuLieuCanXuLy);
                        Logging("ListId invalid." + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => listData), listData) + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => listId), listId), LogType.Error);
                        valid = false;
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
        
        /// <summary>
        /// Kiem tra su ton tai cua danh sach cac id dong thoi lay ve du lieu
        /// </summary>
        /// <param name="id"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        internal bool VerifyIds(List<long> listId, List<HIS_HOLIDAY_POLICIES> listObject)
        {
            bool valid = true;
            try
            {
                if (listId != null && listId.Count > 0)
                {
                    HisHolidayPoliciesFilterQuery filter = new HisHolidayPoliciesFilterQuery();
                    filter.IDs = listId;
                    List<HIS_HOLIDAY_POLICIES> listData = new HisHolidayPoliciesGet().Get(filter);
                    if (listData == null || listId.Count != listData.Count)
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.KXDDDuLieuCanXuLy);
                        Logging("ListId invalid." + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => listData), listData) + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => listId), listId), LogType.Error);
                        valid = false;
                    }
                    else
                    {
                        listObject.AddRange(listData);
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

        /// <summary>
        /// Kiem tra du lieu co o trang thai unlock (su dung doi tuong)
        /// </summary>
        /// <param name="id"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        internal bool IsUnLock(HIS_HOLIDAY_POLICIES data)
        {
            bool valid = true;
            try
            {
                if (IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE != data.IS_ACTIVE)
                {
                    valid = false;
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.DuLieuDangBiKhoa);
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
        
        /// <summary>
        /// Kiem tra du lieu co o trang thai unlock (su dung id)
        /// </summary>
        /// <param name="id"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        internal bool IsUnLock(long id)
        {
            bool valid = true;
            try
            {
                if (!DAOWorker.HisHolidayPoliciesDAO.IsUnLock(id))
                {
                    valid = false;
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.DuLieuDangBiKhoa);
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
        
        /// <summary>
        /// Kiem tra du lieu co o trang thai unlock (su dung danh sach id)
        /// </summary>
        /// <param name="id"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        internal bool IsUnLock(List<long> listId)
        {
            bool valid = true;
            try
            {
                if (listId != null && listId.Count > 0)
                {
                    HisHolidayPoliciesFilterQuery filter = new HisHolidayPoliciesFilterQuery();
                    filter.IDs = listId;
                    List<HIS_HOLIDAY_POLICIES> listData = new HisHolidayPoliciesGet().Get(filter);
                    if (listData != null && listData.Count > 0)
                    {
                        foreach (var data in listData)
                        {
                            if (IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE != data.IS_ACTIVE)
                            {
                                valid = false;
                                break;
                            }
                        }
                        if (!valid)
                        {
                            MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.DuLieuDangBiKhoa);
                        }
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
        
        /// <summary>
        /// Kiem tra du lieu co o trang thai unlock (su dung danh sach data)
        /// </summary>
        /// <param name="id"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        internal bool IsUnLock(List<HIS_HOLIDAY_POLICIES> listData)
        {
            bool valid = true;
            try
            {
                if (listData != null && listData.Count > 0)
                {
                    foreach (var data in listData)
                    {
                        if (IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE != data.IS_ACTIVE) //khong duoc goi ham IsUnLock(data) vi vi pham nguyen tac doc lap
                        {
                            valid = false;
                            break;
                        }
                    }
                    if (!valid)
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.DuLieuDangBiKhoa);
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
        
        internal bool CheckConstraint(long id)
        {
            bool valid = true;
            try
            {
                /*List<XXX> hisXXXs = new HisXXXGet().GetByHisHolidayPoliciesId(id);
                if (IsNotNullOrEmpty(hisXXXs))
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisXXX_TonTaiDuLieu);
                    return false;
                }*/
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        internal bool ValidDuplicate(HIS_HOLIDAY_POLICIES data)
        {
            bool valid = true;
            try
            {
                if (data == null || !data.IS_ACTIVE.HasValue || data.IS_ACTIVE.Value != IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE)
                    return valid;

                HisHolidayPoliciesFilterQuery filter = new HisHolidayPoliciesFilterQuery();
                filter.IS_ACTIVE = IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE;
                
                List<HIS_HOLIDAY_POLICIES> existingPolicies = new HisHolidayPoliciesGet().Get(filter);
                if (IsNotNullOrEmpty(existingPolicies))
                {
                    foreach (var existing in existingPolicies)
                    {
                        if (data.ID == existing.ID)
                            continue;

                        if (data.HOLIDAY_POLICIES_TYPE != existing.HOLIDAY_POLICIES_TYPE)
                            continue;

                        if (data.PATIENT_TYPE_ID != existing.PATIENT_TYPE_ID)
                            continue;

                        if (!data.TIME_FROM.HasValue || !data.TIME_TO.HasValue || 
                            !existing.TIME_FROM.HasValue || !existing.TIME_TO.HasValue)
                            continue;

                        bool hasTimeOverlap = data.TIME_FROM.Value < existing.TIME_TO.Value && 
                                             data.TIME_TO.Value > existing.TIME_FROM.Value;

                        if (!hasTimeOverlap)
                            continue;

                        bool isDuplicate = false;
                        string dayName = "";
                        string timeFrom = "";
                        string timeTo = "";

                        if (data.HOLIDAY_POLICIES_TYPE == 1)
                        {
                            if (data.DAY_OF_WEEK.HasValue && existing.DAY_OF_WEEK.HasValue && 
                                data.DAY_OF_WEEK.Value == existing.DAY_OF_WEEK.Value)
                            {
                                isDuplicate = true;
                                dayName = GetDayOfWeekName(data.DAY_OF_WEEK.Value);
                                timeFrom = FormatTimeFromLong(existing.TIME_FROM.Value);
                                timeTo = FormatTimeFromLong(existing.TIME_TO.Value);
                            }
                        }
                        else if (data.HOLIDAY_POLICIES_TYPE == 2)
                        {
                            if (data.DAY_OF_YEAR.HasValue && existing.DAY_OF_YEAR.HasValue && 
                                data.DAY_OF_YEAR.Value == existing.DAY_OF_YEAR.Value)
                            {
                                isDuplicate = true;
                                dayName = FormatDayOfYear(existing.DAY_OF_YEAR.Value);
                                timeFrom = FormatTimeFromLong(existing.TIME_FROM.Value);
                                timeTo = FormatTimeFromLong(existing.TIME_TO.Value);
                            }
                        }
                        else if (data.HOLIDAY_POLICIES_TYPE == 3)
                        {
                            if (data.HOLIDAY.HasValue && existing.HOLIDAY.HasValue && 
                                data.HOLIDAY.Value == existing.HOLIDAY.Value)
                            {
                                isDuplicate = true;
                                dayName = FormatDateFromInt(existing.HOLIDAY.Value);
                                timeFrom = FormatTimeFromLong(existing.TIME_FROM.Value);
                                timeTo = FormatTimeFromLong(existing.TIME_TO.Value);
                            }
                        }

                        if (isDuplicate)
                        {
                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_CanhBaoTrungLapChongCheoKhungGio, GetPatientTypeName(existing.PATIENT_TYPE_ID), dayName, timeFrom, timeTo);
                            valid = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return valid;
        }

        private string GetDayOfWeekName(short dayOfWeek)
        {
            switch (dayOfWeek)
            {
                case 1: return "Chủ nhật";
                case 2: return "thứ 2";
                case 3: return "thứ 3";
                case 4: return "thứ 4";
                case 5: return "thứ 5";
                case 6: return "thứ 6";
                case 7: return "thứ 7";
                default: return "thứ " + dayOfWeek;
            }
        }

        private string GetPatientTypeName(long? patientTypeId)
        {
            if (!patientTypeId.HasValue)
                return "";

            var patientType = MOS.MANAGER.Config.HisPatientTypeCFG.DATA.FirstOrDefault(o => o.ID == patientTypeId.Value);
            return patientType != null ? patientType.PATIENT_TYPE_NAME : "";
        }

        private string FormatTimeFromLong(long timeValue)
        {
            int hours = (int)(timeValue / 10000);
            int minutes = (int)((timeValue % 10000) / 100);
            return string.Format("{0}:{1:D2}", hours, minutes);
        }

        private string FormatDayOfYear(short dayOfYear)
        {
            int month = (dayOfYear - 1) / 31 + 1;
            int day = (dayOfYear - 1) % 31 + 1;
            return string.Format("{0:D2}/{1:D2}", day, month);
        }

        private string FormatDateFromInt(int dateValue)
        {
            string dateStr = dateValue.ToString();
            if (dateStr.Length == 8)
            {
                string day = dateStr.Substring(6, 2);
                string month = dateStr.Substring(4, 2);
                string year = dateStr.Substring(0, 4);
                return string.Format("{0}/{1}/{2}", day, month, year);
            }
            return dateStr;
        }
    }
}
