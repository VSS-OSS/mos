using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisServiceReq.BloodStock
{
    /// <summary>
    /// BVNTP: khoa dong mau cua y lenh tui khi kho mau ngoai da xuat tui (BLOOD_STOCK_STT = Da xuat).
    /// Cau hinh tai khoan kho mau trong => cho qua ngay (khong truy van them).
    /// </summary>
    class HisServiceReqBloodStockCheck : BusinessBase
    {
        internal HisServiceReqBloodStockCheck()
            : base()
        {
        }

        internal HisServiceReqBloodStockCheck(CommonParam param)
            : base(param)
        {
        }

        private static bool IsExported(HIS_SERVICE_REQ serviceReq)
        {
            return serviceReq != null && serviceReq.BLOOD_STOCK_STT == HisServiceReqBloodStockUtil.STT__DA_XUAT;
        }

        /// <summary>
        /// Xoa y lenh: chan y lenh tui da duoc kho mau xuat
        /// </summary>
        internal bool IsAllowDeleteServiceReq(HIS_SERVICE_REQ serviceReq)
        {
            return this.IsAllowDeleteServiceReq(serviceReq != null ? new List<HIS_SERVICE_REQ>() { serviceReq } : null);
        }

        internal bool IsAllowDeleteServiceReq(List<HIS_SERVICE_REQ> serviceReqs)
        {
            bool valid = true;
            try
            {
                if (!HisServiceReqBloodStockUtil.IsEnabled || !IsNotNullOrEmpty(serviceReqs))
                {
                    return true;
                }
                HIS_SERVICE_REQ exported = serviceReqs.FirstOrDefault(IsExported);
                if (exported != null)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisServiceReq_TuiMauDaXuatKhongTheXoaYLenh, exported.SERVICE_REQ_CODE);
                    return false;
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
        /// Sua chi dinh: chan bo dong che pham cua y lenh tui da duoc kho mau xuat. Them/bot xet nghiem van theo quy tac hien tai
        /// </summary>
        internal bool IsAllowRemoveBloodLine(HIS_SERVICE_REQ serviceReq, List<HIS_SERE_SERV> sereServs, List<long> deleteSereServIds)
        {
            bool valid = true;
            try
            {
                if (!HisServiceReqBloodStockUtil.IsEnabled || !IsExported(serviceReq) || !IsNotNullOrEmpty(deleteSereServIds) || !IsNotNullOrEmpty(sereServs))
                {
                    return true;
                }
                HIS_SERE_SERV bloodLine = sereServs.FirstOrDefault(o => deleteSereServIds.Contains(o.ID) && HisServiceReqBloodStockUtil.IsBloodProduct(o));
                if (bloodLine != null)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisServiceReq_TuiMauDaXuatKhongTheBoDongMau, bloodLine.TDL_SERVICE_NAME, serviceReq.SERVICE_REQ_CODE);
                    return false;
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
        /// Danh dau "Khong thuc hien": chan danh dau dong che pham cua y lenh tui da duoc kho mau xuat. Bo danh dau van duoc
        /// </summary>
        /// <param name="data">Du lieu cap nhat (gia tri moi)</param>
        /// <param name="affectList">Cac dong bi cap nhat (gia tri cu trong DB)</param>
        /// <param name="affectServiceReqs">Y lenh cua cac dong bi cap nhat</param>
        internal bool IsAllowNoExecute(HisSereServPayslipSDO data, List<HIS_SERE_SERV> affectList, List<HIS_SERVICE_REQ> affectServiceReqs)
        {
            bool valid = true;
            try
            {
                if (!HisServiceReqBloodStockUtil.IsEnabled || data == null || data.Field != UpdateField.IS_NO_EXECUTE
                    || !IsNotNullOrEmpty(data.SereServs) || !IsNotNullOrEmpty(affectList) || !IsNotNullOrEmpty(affectServiceReqs))
                {
                    return true;
                }
                List<HIS_SERVICE_REQ> exporteds = affectServiceReqs.Where(IsExported).ToList();
                if (!IsNotNullOrEmpty(exporteds))
                {
                    return true;
                }
                foreach (HIS_SERE_SERV old in affectList)
                {
                    HIS_SERVICE_REQ serviceReq = exporteds.FirstOrDefault(o => o.ID == old.SERVICE_REQ_ID);
                    if (serviceReq == null || !HisServiceReqBloodStockUtil.IsBloodProduct(old) || old.IS_NO_EXECUTE == Constant.IS_TRUE)
                    {
                        continue;
                    }
                    HIS_SERE_SERV newValue = data.SereServs.FirstOrDefault(o => o.ID == old.ID);
                    if (newValue != null && newValue.IS_NO_EXECUTE == Constant.IS_TRUE)
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisServiceReq_TuiMauDaXuatKhongTheDanhDauKhongThucHien, old.TDL_SERVICE_NAME, serviceReq.SERVICE_REQ_CODE);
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
