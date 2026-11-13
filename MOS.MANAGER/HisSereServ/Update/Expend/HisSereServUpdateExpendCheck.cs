using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisSereServ.Update.Expend
{
    /// <summary>
    /// Kiem tra dau vao cho API UpdateExpend (53745 - Them cot hao phi vao man hinh Buong benh).
    /// </summary>
    internal class HisSereServUpdateExpendCheck : BusinessBase
    {
        /// <summary>Hao phi tien giuong (HIS_SERE_SERV.EXPEND_TYPE_ID)</summary>
        private const long EXPEND_TYPE_ID__BED = 1;

        internal HisSereServUpdateExpendCheck()
            : base()
        {
        }

        internal HisSereServUpdateExpendCheck(CommonParam param)
            : base(param)
        {
        }

        internal bool IsValidInput(HisSereServUpdateExpendSDO data)
        {
            bool valid = true;
            try
            {
                if (data == null || data.SereServId <= 0)
                {
                    BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    LogSystem.Warn("HisSereServUpdateExpendSDO khong hop le." + LogUtil.TraceData("data", data));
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

        /// <summary>Dich vu ton tai, chua xoa va gan voi ho so dieu tri</summary>
        internal bool VerifySereServ(long sereServId, ref HIS_SERE_SERV sereServ)
        {
            bool valid = true;
            try
            {
                valid = new HisSereServCheck(param).VerifyId(sereServId, ref sereServ);
                if (valid && (sereServ.IS_DELETE == Constant.IS_TRUE || !sereServ.TDL_TREATMENT_ID.HasValue))
                {
                    BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    LogSystem.Warn("Dich vu da xoa hoac khong co ho so dieu tri." + LogUtil.TraceData("sereServ", sereServ));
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

        /// <summary>
        /// Duoc phep hao phi theo danh muc, cung quy tac voi Bang ke thanh toan:
        /// thuoc luon duoc; vat tu duoc khi loai vat tu khong tich "Khong hao phi" (IS_NOT_EXPEND);
        /// loai khac duoc khi dich vu tich "Cho phep hao phi" (IS_ALLOW_EXPEND).
        /// </summary>
        internal bool IsAllowExpendByCatalog(HIS_SERE_SERV sereServ)
        {
            bool valid = true;
            try
            {
                if (sereServ.TDL_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__THUOC)
                {
                    return true;
                }
                if (sereServ.TDL_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__VT)
                {
                    HIS_MATERIAL_TYPE materialType = HisMaterialTypeCFG.DATA != null ? HisMaterialTypeCFG.DATA.FirstOrDefault(o => o.SERVICE_ID == sereServ.SERVICE_ID) : null;
                    valid = materialType == null || materialType.IS_NOT_EXPEND != Constant.IS_TRUE;
                }
                else
                {
                    V_HIS_SERVICE service = HisServiceCFG.DATA_VIEW != null ? HisServiceCFG.DATA_VIEW.FirstOrDefault(o => o.ID == sereServ.SERVICE_ID) : null;
                    valid = service != null && service.IS_ALLOW_EXPEND == Constant.IS_TRUE;
                }
                if (!valid)
                {
                    MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisSereServ_DichVuKhongDuocPhepHaoPhiTheoDanhMuc, sereServ.TDL_SERVICE_NAME);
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

        /// <summary>Dich vu khong thuoc goi co dinh (PACKAGE_ID co gia tri va goi khong tich IS_NOT_FIXED_SERVICE)</summary>
        internal bool IsNotInFixedPackage(HIS_SERE_SERV sereServ)
        {
            bool valid = true;
            try
            {
                if (sereServ.PACKAGE_ID.HasValue
                    && (HisPackageCFG.NOT_FIXED_SERVICE_PACKAGE_IDS == null || !HisPackageCFG.NOT_FIXED_SERVICE_PACKAGE_IDS.Contains(sereServ.PACKAGE_ID.Value)))
                {
                    MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisSereServ_CacDichVuTrongGoi, sereServ.TDL_SERVICE_NAME);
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

        /// <summary>
        /// Chua phat sinh giao dich: chua thanh toan, chua tam ung dich vu (hoac da hoan ung), chua chot no,
        /// chua xuat hoa don gia tri gia tang. Cac ham kiem tra san co tu dat thong bao rieng nen goi voi param tam,
        /// sau do dat 1 thong bao chung.
        /// </summary>
        internal bool HasNoTransaction(HIS_SERE_SERV sereServ)
        {
            bool valid = true;
            try
            {
                CommonParam tmpParam = new CommonParam();
                HisSereServCheck checker = new HisSereServCheck(tmpParam);
                List<HIS_SERE_SERV> sereServs = new List<HIS_SERE_SERV>() { sereServ };
                List<long> sereServIds = new List<long>() { sereServ.ID };
                bool noTransaction = checker.HasNoBill(sereServs)
                    && checker.HasNoDeposit(sereServIds, true)
                    && checker.HasNoDebt(sereServIds)
                    && checker.HasNoInvoice(sereServs);
                if (tmpParam.HasException)
                {
                    param.HasException = true;
                    valid = false;
                }
                else if (!noTransaction)
                {
                    MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisSereServ_DichVuDaTonTaiGiaoDichKhongChoPhepCapNhat);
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

        /// <summary>Bo tich hao phi khi dich vu dang la hao phi tien giuong thi phai bo hao phi tien giuong truoc</summary>
        internal bool IsValidBedExpend(HIS_SERE_SERV sereServ, bool isExpend)
        {
            bool valid = true;
            try
            {
                if (!isExpend && sereServ.EXPEND_TYPE_ID == EXPEND_TYPE_ID__BED)
                {
                    MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisSereServ_YeuCauBoHaoPhiTienGiuongTruocKhiBoHaoPhi);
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
    }
}
