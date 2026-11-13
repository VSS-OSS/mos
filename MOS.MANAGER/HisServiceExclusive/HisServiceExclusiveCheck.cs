using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisServiceExclusive
{
    partial class HisServiceExclusiveCheck : BusinessBase
    {
        internal HisServiceExclusiveCheck()
            : base()
        {

        }

        internal HisServiceExclusiveCheck(CommonParam paramCheck)
            : base(paramCheck) 
        {

        }

        internal bool VerifyRequireField(HIS_SERVICE_EXCLUSIVE data)
        {
            bool valid = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (data.SERVICE_ID <= 0) throw new ArgumentNullException("data.SERVICE_ID");
                if (data.EXCLUSIVE_ID <= 0) throw new ArgumentNullException("data.EXCLUSIVE_ID");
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
        /// Kiem tra nghiep vu cua danh sach cap dich vu loai tru truoc khi tao moi / cap nhat:
        /// - Khong duoc khai dich vu loai tru voi chinh no (quy tac 13)
        /// - Muc xu ly chi nhan 1 (Canh bao) hoac 2 (Chan)
        /// - SERVICE_ID / EXCLUSIVE_ID phai ton tai trong HIS_SERVICE
        /// - Khong duoc trung cap, tinh ca chieu nguoc lai, ca trong danh sach dau vao
        ///   lan doi chieu voi du lieu dang co trong CSDL (quy tac 14)
        /// </summary>
        internal bool VerifyExclusivePairs(List<HIS_SERVICE_EXCLUSIVE> listData)
        {
            bool valid = true;
            try
            {
                if (!IsNotNullOrEmpty(listData)) return true;

                List<long> serviceIds = new List<long>();
                foreach (var data in listData)
                {
                    if (data.SERVICE_ID == data.EXCLUSIVE_ID)
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisServiceExclusive_KhongDuocKhaiDichVuLoaiTruVoiChinhNo);
                        return false;
                    }
                    if (data.HANDLE_TYPE_ID != HisServiceExclusiveCFG.HANDLE_TYPE_ID__WARNING
                        && data.HANDLE_TYPE_ID != HisServiceExclusiveCFG.HANDLE_TYPE_ID__BLOCK)
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisServiceExclusive_MucXuLyKhongHopLe);
                        return false;
                    }
                    if (!serviceIds.Contains(data.SERVICE_ID)) serviceIds.Add(data.SERVICE_ID);
                    if (!serviceIds.Contains(data.EXCLUSIVE_ID)) serviceIds.Add(data.EXCLUSIVE_ID);
                }

                List<HIS_SERVICE> services = new MOS.MANAGER.HisService.HisServiceGet().GetByIds(serviceIds);
                if (services == null || services.Count != serviceIds.Count)
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.KXDDDuLieuCanXuLy);
                    Logging("Ton tai SERVICE_ID/EXCLUSIVE_ID khong co trong HIS_SERVICE." + LogUtil.TraceData("serviceIds", serviceIds), LogType.Error);
                    return false;
                }

                //Trung cap ngay trong danh sach dau vao (2 chieu)
                for (int i = 0; i < listData.Count; i++)
                {
                    for (int j = i + 1; j < listData.Count; j++)
                    {
                        if (IsSamePair(listData[i], listData[j]))
                        {
                            SetDuplicateMessage(services, listData[i]);
                            return false;
                        }
                    }
                }

                //Trung cap voi du lieu dang co trong CSDL (2 chieu), bo qua chinh ban ghi dang sua
                HisServiceExclusiveFilterQuery filter = new HisServiceExclusiveFilterQuery();
                filter.SERVICE_ID__OR__EXCLUSIVE_IDs = serviceIds;
                List<HIS_SERVICE_EXCLUSIVE> exists = new HisServiceExclusiveGet().Get(filter);
                if (IsNotNullOrEmpty(exists))
                {
                    List<long> updatingIds = listData.Where(o => o.ID > 0).Select(o => o.ID).ToList();
                    foreach (var data in listData)
                    {
                        if (exists.Exists(o => o.ID != data.ID && !updatingIds.Contains(o.ID) && IsSamePair(o, data)))
                        {
                            SetDuplicateMessage(services, data);
                            return false;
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

        internal bool VerifyExclusivePair(HIS_SERVICE_EXCLUSIVE data)
        {
            return VerifyExclusivePairs(new List<HIS_SERVICE_EXCLUSIVE>() { data });
        }

        /// <summary>
        /// 2 ban ghi cung mo ta 1 cap dich vu, khong phan biet chieu khai bao
        /// </summary>
        private bool IsSamePair(HIS_SERVICE_EXCLUSIVE a, HIS_SERVICE_EXCLUSIVE b)
        {
            return (a.SERVICE_ID == b.SERVICE_ID && a.EXCLUSIVE_ID == b.EXCLUSIVE_ID)
                || (a.SERVICE_ID == b.EXCLUSIVE_ID && a.EXCLUSIVE_ID == b.SERVICE_ID);
        }

        private void SetDuplicateMessage(List<HIS_SERVICE> services, HIS_SERVICE_EXCLUSIVE data)
        {
            HIS_SERVICE service = services != null ? services.FirstOrDefault(o => o.ID == data.SERVICE_ID) : null;
            HIS_SERVICE exclusive = services != null ? services.FirstOrDefault(o => o.ID == data.EXCLUSIVE_ID) : null;
            MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisServiceExclusive_CapDichVuLoaiTruDaTonTai,
                service != null ? service.SERVICE_NAME : data.SERVICE_ID.ToString(),
                exclusive != null ? exclusive.SERVICE_NAME : data.EXCLUSIVE_ID.ToString());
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
                if (new HisServiceExclusiveGet().GetById(id) == null)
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
        internal bool VerifyId(long id, ref HIS_SERVICE_EXCLUSIVE data)
        {
            bool valid = true;
            try
            {
                data = new HisServiceExclusiveGet().GetById(id);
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
                    HisServiceExclusiveFilterQuery filter = new HisServiceExclusiveFilterQuery();
                    filter.IDs = listId;
                    List<HIS_SERVICE_EXCLUSIVE> listData = new HisServiceExclusiveGet().Get(filter);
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
        internal bool VerifyIds(List<long> listId, List<HIS_SERVICE_EXCLUSIVE> listObject)
        {
            bool valid = true;
            try
            {
                if (listId != null && listId.Count > 0)
                {
                    HisServiceExclusiveFilterQuery filter = new HisServiceExclusiveFilterQuery();
                    filter.IDs = listId;
                    List<HIS_SERVICE_EXCLUSIVE> listData = new HisServiceExclusiveGet().Get(filter);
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
        internal bool IsUnLock(HIS_SERVICE_EXCLUSIVE data)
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
                if (!DAOWorker.HisServiceExclusiveDAO.IsUnLock(id))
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
                    HisServiceExclusiveFilterQuery filter = new HisServiceExclusiveFilterQuery();
                    filter.IDs = listId;
                    List<HIS_SERVICE_EXCLUSIVE> listData = new HisServiceExclusiveGet().Get(filter);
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
        internal bool IsUnLock(List<HIS_SERVICE_EXCLUSIVE> listData)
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
                /*List<XXX> hisXXXs = new HisXXXGet().GetByHisServiceExclusiveId(id);
                if (IsNotNullOrEmpty(hisXXXs))
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisXXX_TonTaiDuLieu);
                    throw new Exception("Ton tai du lieu XXX, khong cho phep xoa" + LogUtil.TraceData("id", id));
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
