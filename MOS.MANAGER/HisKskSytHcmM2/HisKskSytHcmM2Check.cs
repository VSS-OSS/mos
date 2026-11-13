using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisKskUnderEighteen;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisKskSytHcmM2
{
    partial class HisKskSytHcmM2Check : BusinessBase
    {
        internal HisKskSytHcmM2Check()
            : base()
        {

        }

        internal HisKskSytHcmM2Check(CommonParam paramCheck)
            : base(paramCheck) 
        {

        }

        internal bool VerifyRequireField(HIS_KSK_SYT_HCM_M2 data)
        {
            bool valid = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (data.KSK_UNDER_EIGHTEEN_ID <= 0) throw new ArgumentNullException("data.KSK_UNDER_EIGHTEEN_ID");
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
                if (new HisKskSytHcmM2Get().GetById(id) == null)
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
        internal bool VerifyId(long id, ref HIS_KSK_SYT_HCM_M2 data)
        {
            bool valid = true;
            try
            {
                data = new HisKskSytHcmM2Get().GetById(id);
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
                    HisKskSytHcmM2FilterQuery filter = new HisKskSytHcmM2FilterQuery();
                    filter.IDs = listId;
                    List<HIS_KSK_SYT_HCM_M2> listData = new HisKskSytHcmM2Get().Get(filter);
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
        internal bool VerifyIds(List<long> listId, List<HIS_KSK_SYT_HCM_M2> listObject)
        {
            bool valid = true;
            try
            {
                if (listId != null && listId.Count > 0)
                {
                    HisKskSytHcmM2FilterQuery filter = new HisKskSytHcmM2FilterQuery();
                    filter.IDs = listId;
                    List<HIS_KSK_SYT_HCM_M2> listData = new HisKskSytHcmM2Get().Get(filter);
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
        internal bool IsUnLock(HIS_KSK_SYT_HCM_M2 data)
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
                if (!DAOWorker.HisKskSytHcmM2DAO.IsUnLock(id))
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
                    HisKskSytHcmM2FilterQuery filter = new HisKskSytHcmM2FilterQuery();
                    filter.IDs = listId;
                    List<HIS_KSK_SYT_HCM_M2> listData = new HisKskSytHcmM2Get().Get(filter);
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
        internal bool IsUnLock(List<HIS_KSK_SYT_HCM_M2> listData)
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

        /// <summary>
        /// Ho so KSK duoi 18 tuoi phai ton tai va chua bi xoa
        /// </summary>
        internal bool IsValidKskUnderEighteen(long kskUnderEighteenId)
        {
            bool valid = true;
            try
            {
                HIS_KSK_UNDER_EIGHTEEN kskUnderEighteen = new HisKskUnderEighteenGet().GetById(kskUnderEighteenId);
                if (kskUnderEighteen == null || kskUnderEighteen.IS_DELETE == IMSys.DbConfig.HIS_RS.COMMON.IS_DELETE__TRUE)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisKskSytHcmM2_KhongTimThayHoSoKskDuoi18Tuoi);
                    LogSystem.Warn("Khong tim thay HIS_KSK_UNDER_EIGHTEEN hoac da bi xoa. KSK_UNDER_EIGHTEEN_ID: " + kskUnderEighteenId);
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
        /// Moi ho so KSK duoi 18 tuoi chi co 1 ban ghi Mau 02 (tinh ca ban ghi da xoa mem vi rang buoc UK1 o DB)
        /// </summary>
        internal bool IsNotExistsByKskUnderEighteen(List<long> kskUnderEighteenIds)
        {
            bool valid = true;
            try
            {
                if (kskUnderEighteenIds == null || kskUnderEighteenIds.Count == 0) return true;
                if (kskUnderEighteenIds.Distinct().Count() != kskUnderEighteenIds.Count)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisKskSytHcmM2_HoSoDaCoDuLieuMau02);
                    LogSystem.Warn("Danh sach gui len co 2 ban ghi Mau 02 cung 1 ho so KSK duoi 18 tuoi." + LogUtil.TraceData("kskUnderEighteenIds", kskUnderEighteenIds));
                    return false;
                }
                HisKskSytHcmM2FilterQuery filter = new HisKskSytHcmM2FilterQuery();
                filter.KSK_UNDER_EIGHTEEN_IDs = kskUnderEighteenIds;
                List<HIS_KSK_SYT_HCM_M2> exists = new HisKskSytHcmM2Get().Get(filter);
                if (IsNotNullOrEmpty(exists))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisKskSytHcmM2_HoSoDaCoDuLieuMau02);
                    LogSystem.Warn("Ho so KSK duoi 18 tuoi da co ban ghi Mau 02." + LogUtil.TraceData("KSK_UNDER_EIGHTEEN_IDs", exists.Select(o => o.KSK_UNDER_EIGHTEEN_ID).ToList()));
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
        /// Khi cap nhat khong duoc doi sang ho so KSK duoi 18 tuoi khac
        /// </summary>
        internal bool IsNotChangeKskUnderEighteen(HIS_KSK_SYT_HCM_M2 data, HIS_KSK_SYT_HCM_M2 raw)
        {
            bool valid = true;
            try
            {
                if (data.KSK_UNDER_EIGHTEEN_ID != raw.KSK_UNDER_EIGHTEEN_ID)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisKskSytHcmM2_KhongChoPhepDoiHoSoKsk);
                    LogSystem.Warn("Khong cho phep doi KSK_UNDER_EIGHTEEN_ID. ID: " + raw.ID + ", cu: " + raw.KSK_UNDER_EIGHTEEN_ID + ", moi: " + data.KSK_UNDER_EIGHTEEN_ID);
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

        internal bool CheckConstraint(long id)
        {
            bool valid = true;
            try
            {
                /*List<XXX> hisXXXs = new HisXXXGet().GetByHisKskSytHcmM2Id(id);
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
    }
}
