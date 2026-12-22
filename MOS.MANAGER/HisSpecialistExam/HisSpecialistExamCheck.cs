using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSpecialistExam
{
    partial class HisSpecialistExamCheck : BusinessBase
    {
        private const short INVITE_TYPE__HOI_CHAN = 2;

        internal HisSpecialistExamCheck()
            : base()
        {

        }

        internal HisSpecialistExamCheck(CommonParam paramCheck)
            : base(paramCheck) 
        {

        }

        /// <summary>
        /// Kiem tra muc do cua yeu cau moi: neu co gia tri thi phai thuoc {1 - Thuong, 2 - Khan}
        /// </summary>
        internal bool VerifyUrgencyLevel(HIS_SPECIALIST_EXAM data)
        {
            bool valid = true;
            try
            {
                if (data != null && data.URGENCY_LEVEL.HasValue
                    && data.URGENCY_LEVEL.Value != 1 && data.URGENCY_LEVEL.Value != 2)
                {
                    valid = false;
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisSpecialistExam_MucDoKhongHopLe);
                    Logging("URGENCY_LEVEL invalid." + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => data), data), LogType.Error);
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

        internal bool VerifyRequireField(HIS_SPECIALIST_EXAM data)
        {
            bool valid = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (!data.TREATMENT_ID.HasValue) throw new ArgumentNullException("data.TREATMENT_ID");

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
                if (new HisSpecialistExamGet().GetById(id) == null)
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
        internal bool VerifyId(long id, ref HIS_SPECIALIST_EXAM data)
        {
            bool valid = true;
            try
            {
                data = new HisSpecialistExamGet().GetById(id);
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
                    HisSpecialistExamFilterQuery filter = new HisSpecialistExamFilterQuery();
                    filter.IDs = listId;
                    List<HIS_SPECIALIST_EXAM> listData = new HisSpecialistExamGet().Get(filter);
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
        internal bool VerifyIds(List<long> listId, List<HIS_SPECIALIST_EXAM> listObject)
        {
            bool valid = true;
            try
            {
                if (listId != null && listId.Count > 0)
                {
                    HisSpecialistExamFilterQuery filter = new HisSpecialistExamFilterQuery();
                    filter.IDs = listId;
                    List<HIS_SPECIALIST_EXAM> listData = new HisSpecialistExamGet().Get(filter);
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
        internal bool IsUnLock(HIS_SPECIALIST_EXAM data)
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
                if (!DAOWorker.HisSpecialistExamDAO.IsUnLock(id))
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
                    HisSpecialistExamFilterQuery filter = new HisSpecialistExamFilterQuery();
                    filter.IDs = listId;
                    List<HIS_SPECIALIST_EXAM> listData = new HisSpecialistExamGet().Get(filter);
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
        internal bool IsUnLock(List<HIS_SPECIALIST_EXAM> listData)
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
                /*List<XXX> hisXXXs = new HisXXXGet().GetByHisSpecialistExamId(id);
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

        /// <summary>
        /// Kiem tra moi kham da duoc duyet (IS_APPROVAL = 1)
        /// </summary>
        internal bool IsApproved(HIS_SPECIALIST_EXAM data)
        {
            bool valid = true;
            try
            {
                if (data == null || data.IS_APPROVAL != MOS.UTILITY.Constant.IS_TRUE)
                {
                    valid = false;
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisSpecialistExam_ChiDuocDanhDauDaMoKhiMoiKhamDaDuyet);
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
        /// Kiem tra moi kham chua duoc danh dau "Da mo" (IS_OPERATED != 1)
        /// </summary>
        internal bool IsNotOperated(HIS_SPECIALIST_EXAM data)
        {
            bool valid = true;
            try
            {
                if (data != null && data.IS_OPERATED == MOS.UTILITY.Constant.IS_TRUE)
                {
                    valid = false;
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisSpecialistExam_BenhNhanDaDuocDanhDauDaMo);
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
        /// Kiem tra quyen danh dau "Da mo":
        /// loginname hien tai phai la Nguoi tao (CREATOR) hoac co trong danh sach Nguoi duyet kham (EXAM_EXECUTE_LOGINNAME)
        /// </summary>
        internal bool HasMarkOperatedPermission(HIS_SPECIALIST_EXAM data, string loginname)
        {
            bool valid = true;
            try
            {
                bool isCreator = !string.IsNullOrWhiteSpace(loginname)
                    && !string.IsNullOrWhiteSpace(data.CREATOR)
                    && string.Equals(data.CREATOR.Trim(), loginname.Trim(), StringComparison.OrdinalIgnoreCase);

                bool isExamExecutor = false;
                if (!string.IsNullOrWhiteSpace(loginname) && !string.IsNullOrWhiteSpace(data.EXAM_EXECUTE_LOGINNAME))
                {
                    string trimmedLogin = loginname.Trim();
                    string[] executors = data.EXAM_EXECUTE_LOGINNAME.Split(',');
                    foreach (var item in executors)
                    {
                        if (!string.IsNullOrWhiteSpace(item) && string.Equals(item.Trim(), trimmedLogin, StringComparison.OrdinalIgnoreCase))
                        {
                            isExamExecutor = true;
                            break;
                        }
                    }
                }

                if (!isCreator && !isExamExecutor)
                {
                    valid = false;
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.Common_BanKhongCoQuyenThucHienChucNangNay);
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
        /// TK-248: Chan duyet loi moi da qua so gio hieu luc (MOS.HIS_SPECIALIST_EXAM.INVITE_VALID_HOURS) tinh tu thoi gian moi.
        /// Chi ap dung khi chuyen sang trang thai "Duyet" (IS_APPROVAL = 1) tu trang thai chua duyet/tu choi.
        /// Khong ap dung cho kham tien me. Tu choi (IS_APPROVAL = 2) van duoc phep.
        /// </summary>
        internal bool IsNotExpiredForApproval(HIS_SPECIALIST_EXAM raw, HIS_SPECIALIST_EXAM data)
        {
            bool valid = true;
            try
            {
                long hours = MOS.MANAGER.Config.HisSpecialistExamCFG.INVITE_VALID_HOURS;
                if (hours <= 0
                    || raw == null || data == null
                    || data.IS_APPROVAL != MOS.UTILITY.Constant.IS_TRUE
                    || raw.IS_APPROVAL == MOS.UTILITY.Constant.IS_TRUE
                    || raw.IS_EXAM_ANESTHESIA == MOS.UTILITY.Constant.IS_TRUE
                    || !raw.INVITE_TIME.HasValue || raw.INVITE_TIME.Value <= 0)
                {
                    return true;
                }

                System.DateTime? inviteTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(raw.INVITE_TIME.Value);
                long? now = Inventec.Common.DateTime.Get.Now();
                if (!inviteTime.HasValue || !now.HasValue)
                {
                    return true;
                }

                long? deadline = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(inviteTime.Value.AddHours(hours));
                if (deadline.HasValue && now.Value > deadline.Value)
                {
                    valid = false;
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisSpecialistExam_LoiMoiDaQuaHanKhongDuocDuyet,
                        hours.ToString(), Inventec.Common.DateTime.Convert.TimeNumberToTimeStringWithoutSecond(raw.INVITE_TIME.Value));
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
        /// TK-248: Khi bat MOS.HIS_SPECIALIST_EXAM.IS_LOCK_APPROVAL_AFTER_DEBATE = 1, loi moi hoi chan (INVITE_TYPE = 2) da duyet
        /// ma ho so da co bien ban hoi chan (chua xoa) lap tu thoi gian moi tro ve sau thi khong duoc sua noi dung duyet / huy duyet.
        /// </summary>
        internal bool IsNotLockedByDebate(HIS_SPECIALIST_EXAM raw)
        {
            bool valid = true;
            try
            {
                if (!MOS.MANAGER.Config.HisSpecialistExamCFG.IS_LOCK_APPROVAL_AFTER_DEBATE
                    || raw == null
                    || raw.INVITE_TYPE != INVITE_TYPE__HOI_CHAN
                    || raw.IS_APPROVAL != MOS.UTILITY.Constant.IS_TRUE
                    || !raw.TREATMENT_ID.HasValue)
                {
                    return true;
                }

                long? fromTime = raw.INVITE_TIME ?? raw.CREATE_TIME;
                MOS.MANAGER.HisDebate.HisDebateFilterQuery filter = new MOS.MANAGER.HisDebate.HisDebateFilterQuery();
                filter.TREATMENT_ID = raw.TREATMENT_ID.Value;
                filter.CREATE_TIME_FROM = fromTime;
                List<HIS_DEBATE> debates = new MOS.MANAGER.HisDebate.HisDebateGet().Get(filter);
                HIS_DEBATE first = debates != null
                    ? System.Linq.Enumerable.FirstOrDefault(System.Linq.Enumerable.OrderBy(
                        System.Linq.Enumerable.Where(debates, o => o.IS_DELETE != MOS.UTILITY.Constant.IS_TRUE),
                        o => o.CREATE_TIME ?? 0))
                    : null;
                if (first != null)
                {
                    valid = false;
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisSpecialistExam_DaLapBienBanHoiChanKhongDuocSuaHuyDuyet,
                        Inventec.Common.DateTime.Convert.TimeNumberToTimeStringWithoutSecond(first.CREATE_TIME ?? 0));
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
