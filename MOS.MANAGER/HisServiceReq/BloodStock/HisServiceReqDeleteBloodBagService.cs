using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisEmployee;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisSereServ.Delete;
using MOS.MANAGER.HisTransReq.CreateByService;
using MOS.MANAGER.HisTreatment;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisServiceReq.BloodStock
{
    /// <summary>
    /// BVNTP - "Xoa dong mau": kho mau ngoai da hoan tra hoac huy tui => khoa bo dong che pham khoi y lenh tui
    /// (khong tinh tien mau), giu xet nghiem va ket qua. Duoc ca khi y lenh da lay mau/hoan thanh (Sua chi dinh khong lam duoc).
    /// Khong doi trang thai y lenh, khong doi trang thai kho, khong gui Labconn, khong gui kho mau.
    /// </summary>
    class HisServiceReqDeleteBloodBagService : BusinessBase
    {
        private HisSereServDeleteSql hisSereServDelete;
        private long? updatedServiceReqId;
        private string beforeTdlServiceIds;

        internal HisServiceReqDeleteBloodBagService()
            : base()
        {
            this.Init();
        }

        internal HisServiceReqDeleteBloodBagService(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisSereServDelete = new HisSereServDeleteSql(param);
        }

        internal bool Run(HisServiceReqSDO data, ref bool resultData)
        {
            bool result = false;
            try
            {
                HIS_SERVICE_REQ raw = null;
                HIS_TREATMENT treatment = null;
                WorkPlaceSDO workPlace = null;
                List<HIS_SERE_SERV> sereServs = null;
                List<HIS_SERE_SERV> bloodLines = null;
                HisServiceReqCheck checker = new HisServiceReqCheck(param);
                HisTreatmentCheck treatmentChecker = new HisTreatmentCheck(param);

                bool valid = IsNotNull(data) && data.Id.HasValue && data.Id.Value > 0;
                if (!valid)
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                }
                valid = valid && this.IsEnabled();
                valid = valid && checker.VerifyId(data.Id.Value, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && this.HasWorkPlaceInfo(data.RequestRoomId, ref workPlace);
                valid = valid && this.IsValidBloodStock(raw, ref sereServs, ref bloodLines);
                valid = valid && this.IsAllowedUser(raw);
                valid = valid && this.IsNotPaid(bloodLines);
                valid = valid && treatmentChecker.IsUnLock(raw.TREATMENT_ID, ref treatment);
                valid = valid && treatmentChecker.IsUnTemporaryLock(treatment);
                valid = valid && treatmentChecker.IsUnpause(treatment);
                valid = valid && treatmentChecker.IsUnLockHein(treatment);
                if (valid)
                {
                    if (!this.hisSereServDelete.Run(bloodLines))
                    {
                        throw new Exception("Xoa dong che pham mau that bai. Rollback du lieu");
                    }

                    this.UpdateTdlServiceIds(raw, sereServs, bloodLines);

                    //Tinh lai tien ho so sau khi bo dong che pham
                    if (!new HisSereServUpdateHein(param, treatment, false).UpdateDb())
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisPatientTypeAlter_CapNhatGiaVaThongTinBaoHiemChoDichVuThatBai);
                        throw new Exception("Cap nhat gia, thong tin bao hiem that bai. Rollback du lieu");
                    }

                    //Yeu cau thanh toan chi tiet dich vu: nhu Sua chi dinh khi co xoa dich vu
                    if (!new HisTransReqCreateByService(param).Run(treatment, new List<HIS_SERVICE_REQ>() { raw }, workPlace.RoomId, workPlace.BranchId))
                    {
                        LogSystem.Error("Tao HisTransReq that bai");
                    }

                    string action = raw.BLOOD_STOCK_STT == HisServiceReqBloodStockUtil.STT__KHO_HUY ? "hủy" : "hoàn trả";
                    new EventLogGenerator(EventLog.Enum.HisServiceReq_XoaDongMauSauKhiKhoMauHoanTraHuy, string.Join(", ", bloodLines.Select(o => o.TDL_SERVICE_CODE).Distinct()), action)
                        .TreatmentCode(treatment.TREATMENT_CODE)
                        .ServiceReqCode(raw.SERVICE_REQ_CODE)
                        .Run();
                    result = true;
                    resultData = true;
                }
            }
            catch (Exception ex)
            {
                this.Rollback();
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
                resultData = false;
            }
            return result;
        }

        private bool IsEnabled()
        {
            if (!HisServiceReqBloodStockUtil.IsEnabled)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisServiceReq_ChuaCauHinhTaiKhoanKhoMau, HisServiceReqCFG.BLOOD_BAG_EXTERNAL_STOCK_LOGINNAME_CFG);
                return false;
            }
            return true;
        }

        /// <summary>
        /// Y lenh tui da gui kho, kho da hoan tra/huy, con dong che pham va con xet nghiem
        /// </summary>
        private bool IsValidBloodStock(HIS_SERVICE_REQ raw, ref List<HIS_SERE_SERV> sereServs, ref List<HIS_SERE_SERV> bloodLines)
        {
            if (!raw.BLOOD_STOCK_STT.HasValue)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisServiceReq_KhongPhaiYLenhTuiMauGuiKho, raw.SERVICE_REQ_CODE);
                return false;
            }
            if (raw.BLOOD_STOCK_STT != HisServiceReqBloodStockUtil.STT__HOAN_TRA && raw.BLOOD_STOCK_STT != HisServiceReqBloodStockUtil.STT__KHO_HUY)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisServiceReq_TuiMauChuaHoanTraHoacHuyKhongTheXoaDongMau, raw.SERVICE_REQ_CODE, HisServiceReqBloodStockUtil.GetSttName(raw.BLOOD_STOCK_STT));
                return false;
            }

            List<HIS_SERE_SERV> all = new HisSereServGet().GetByServiceReqId(raw.ID);
            sereServs = all != null ? all.Where(o => o.IS_DELETE != Constant.IS_TRUE).ToList() : new List<HIS_SERE_SERV>();
            bloodLines = sereServs.Where(HisServiceReqBloodStockUtil.IsBloodProduct).ToList();
            if (!IsNotNullOrEmpty(bloodLines))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisServiceReq_YLenhKhongConDongMau, raw.SERVICE_REQ_CODE);
                return false;
            }
            List<long> bloodLineIds = bloodLines.Select(o => o.ID).ToList();
            if (!sereServs.Exists(o => !bloodLineIds.Contains(o.ID)))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisServiceReq_YLenhChiCoDongMauDungXoaYLenh, raw.SERVICE_REQ_CODE);
                return false;
            }
            return true;
        }

        /// <summary>
        /// Nhu Sua chi dinh: chi nguoi chi dinh, nguoi tao hoac quan tri
        /// </summary>
        private bool IsAllowedUser(HIS_SERVICE_REQ raw)
        {
            string loginName = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
            if (raw.REQUEST_LOGINNAME != loginName && raw.CREATOR != loginName && !HisEmployeeUtil.IsAdmin())
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisServiceReq_KhongChoPhepSuaPhieuChiDinhCuaNguoiKhacTao);
                return false;
            }
            return true;
        }

        /// <summary>
        /// Nhu Sua chi dinh khi bo dich vu: dong che pham chua thanh toan, chua xuat hoa don, chua ghi no, chua tam ung
        /// </summary>
        private bool IsNotPaid(List<HIS_SERE_SERV> bloodLines)
        {
            HisSereServCheck checker = new HisSereServCheck(param);
            return checker.HasNoBill(bloodLines)
                && checker.HasNoInvoice(bloodLines)
                && checker.HasNoDebt(bloodLines)
                && checker.HasNoDeposit(bloodLines.Select(o => o.ID).ToList(), true);
        }

        /// <summary>
        /// Cap nhat danh sach dich vu cua y lenh (TDL_SERVICE_IDS) sau khi bo dong che pham.
        /// Khong dung cap nhat y lenh day du de khong danh dau gui lai Labconn (LIS_STT_ID, IS_UPDATED_EXT)
        /// </summary>
        private void UpdateTdlServiceIds(HIS_SERVICE_REQ raw, List<HIS_SERE_SERV> sereServs, List<HIS_SERE_SERV> bloodLines)
        {
            List<long> bloodLineIds = bloodLines.Select(o => o.ID).ToList();
            string tdlServiceIds = String.Join(";", sereServs.Where(o => !bloodLineIds.Contains(o.ID)).Select(o => o.SERVICE_ID).ToList());
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            string sql = "UPDATE HIS_SERVICE_REQ SET TDL_SERVICE_IDS = :" + SqlBind.AddP(sqlParams, tdlServiceIds) + " WHERE ID = :" + SqlBind.AddP(sqlParams, raw.ID);
            if (!DAOWorker.SqlDAO.Execute(sql, sqlParams))
            {
                throw new Exception("Cap nhat TDL_SERVICE_IDS cua y lenh that bai. Rollback du lieu");
            }
            this.updatedServiceReqId = raw.ID;
            this.beforeTdlServiceIds = raw.TDL_SERVICE_IDS;
            raw.TDL_SERVICE_IDS = tdlServiceIds;
        }

        private void Rollback()
        {
            try
            {
                if (this.updatedServiceReqId.HasValue)
                {
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    string sql = "UPDATE HIS_SERVICE_REQ SET TDL_SERVICE_IDS = :" + SqlBind.AddP(sqlParams, this.beforeTdlServiceIds) + " WHERE ID = :" + SqlBind.AddP(sqlParams, this.updatedServiceReqId.Value);
                    if (!DAOWorker.SqlDAO.Execute(sql, sqlParams))
                    {
                        LogSystem.Warn("Rollback TDL_SERVICE_IDS that bai. SERVICE_REQ_ID: " + this.updatedServiceReqId.Value);
                    }
                }
                this.hisSereServDelete.Rollback();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
