using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisSereServ.UpdateNurseExecute
{
    /// <summary>
    /// Kiem tra dau vao cho API UpdateNurseExecute (PTTK_XXXXX_Thuc_Hien_Y_Lenh_CLS_Man_Hinh_Buong_Benh, muc B.3.2.1).
    /// </summary>
    internal class HisSereServUpdateNurseExecuteCheck : BusinessBase
    {
        /// <summary>
        /// 6 loai dich vu duoc coi la can lam sang — dung tap loai cua tab "CLS" tren man Buong benh
        /// (R1: Xet nghiem, CDHA, Sieu am, Noi soi, Tham do chuc nang, Giai phau benh ly).
        /// </summary>
        private static readonly List<long> CLS_SERVICE_TYPE_IDS = new List<long>
        {
            IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__XN,
            IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__CDHA,
            IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__SA,
            IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__NS,
            IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__TDCN,
            IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__GPBL
        };

        internal HisSereServUpdateNurseExecuteCheck()
            : base()
        {
        }

        internal HisSereServUpdateNurseExecuteCheck(CommonParam param)
            : base(param)
        {
        }

        internal static bool IsClsServiceType(long serviceTypeId)
        {
            return CLS_SERVICE_TYPE_IDS.Contains(serviceTypeId);
        }

        /// <summary>Danh sach khong rong, moi phan tu co SereServId > 0, khong trung Id</summary>
        internal bool IsValidInput(List<HisSereServNurseExecuteSDO> data)
        {
            bool valid = true;
            try
            {
                if (!IsNotNullOrEmpty(data)
                    || data.Any(o => o == null || o.SereServId <= 0)
                    || data.Select(o => o.SereServId).Distinct().Count() != data.Count)
                {
                    BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    LogSystem.Warn("HisSereServNurseExecuteSDO khong hop le (rong / SereServId <= 0 / trung Id)." + LogUtil.TraceData("data", data));
                    valid = false;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                valid = false;
            }
            return valid;
        }

        /// <summary>Dich vu ton tai (chua xoa) va khong bi khoa (IS_ACTIVE = 1)</summary>
        internal bool VerifySereServs(List<HisSereServNurseExecuteSDO> data, List<HIS_SERE_SERV> sereServs)
        {
            bool valid = true;
            try
            {
                HisSereServCheck checker = new HisSereServCheck(param);
                List<long> ids = data.Select(o => o.SereServId).Distinct().ToList();
                valid = valid && checker.VerifyIds(ids, sereServs);
                valid = valid && checker.IsUnLock(sereServs);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                valid = false;
            }
            return valid;
        }

        /// <summary>
        /// R1: dich vu phai thuoc 6 loai CLS.
        /// R6: khi danh dau da thuc hien, thoi gian bat buoc, >= thoi gian y lenh va <= thoi diem hien tai.
        /// Khong kiem tra trang thai y lenh, khoa vien phi / BHYT, ket thuc dieu tri (R9, R11).
        /// </summary>
        internal bool IsValidExecuteInfo(List<HisSereServNurseExecuteSDO> data, List<HIS_SERE_SERV> sereServs)
        {
            bool valid = true;
            try
            {
                long now = Inventec.Common.DateTime.Get.Now() ?? 0;
                foreach (HIS_SERE_SERV sereServ in sereServs)
                {
                    HisSereServNurseExecuteSDO sdo = data.FirstOrDefault(o => o.SereServId == sereServ.ID);
                    if (sdo == null)
                    {
                        continue;
                    }
                    if (!IsClsServiceType(sereServ.TDL_SERVICE_TYPE_ID))
                    {
                        MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisSereServ_DichVuKhongThuocNhomCanLamSang, sereServ.TDL_SERVICE_CODE);
                        return false;
                    }
                    if (!sdo.IsExecuted)
                    {
                        continue;
                    }
                    if (!sdo.ExecuteTime.HasValue || sdo.ExecuteTime.Value <= 0)
                    {
                        MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisSereServ_ChuaNhapThoiGianThucHienYLenh, sereServ.TDL_SERVICE_CODE);
                        return false;
                    }
                    if (sdo.ExecuteTime.Value < sereServ.TDL_INTRUCTION_TIME)
                    {
                        MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisSereServ_ThoiGianThucHienYLenhNhoHonThoiGianYLenh, sereServ.TDL_SERVICE_CODE, Inventec.Common.DateTime.Convert.TimeNumberToTimeString(sereServ.TDL_INTRUCTION_TIME));
                        return false;
                    }
                    if (now > 0 && sdo.ExecuteTime.Value > now)
                    {
                        MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisSereServ_ThoiGianThucHienYLenhLonHonThoiGianHienTai, sereServ.TDL_SERVICE_CODE);
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                valid = false;
            }
            return valid;
        }
    }
}
