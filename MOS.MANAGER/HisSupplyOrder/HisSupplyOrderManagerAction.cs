using Inventec.Core;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisAnticipate;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisSupplyOrder
{
    /// <summary>
    /// Cac api nghiep vu don dat hang (quy trinh cung ung)
    /// </summary>
    public partial class HisSupplyOrderManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<HisSupplyOrderBalanceSDO>> GetBalance(HisSupplyOrderBalanceFilter filter)
        {
            ApiResultObject<List<HisSupplyOrderBalanceSDO>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                if (valid && filter.MediStockId <= 0)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.StockByWarehouse_ChuaChonKho);
                    valid = false;
                }
                valid = valid && HisAnticipateSupplyUtil.CheckMediStockInScope(param, filter.MediStockId);
                List<HisSupplyOrderBalanceSDO> resultData = null;
                if (valid)
                {
                    resultData = HisSupplyOrderUtil.GetBalance(filter.MediStockId, filter.MedicineTypeIds, filter.MaterialTypeIds).Values.ToList();
                }
                result = this.PackResult(resultData, resultData != null);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }
            return result;
        }

        [Logger]
        public ApiResultObject<List<HisSupplyOrderResultSDO>> SaveDraft(HisSupplyOrderSaveDraftSDO data)
        {
            ApiResultObject<List<HisSupplyOrderResultSDO>> result = new ApiResultObject<List<HisSupplyOrderResultSDO>>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                List<HisSupplyOrderResultSDO> resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisSupplyOrderSaveDraft(param).Run(data, ref resultData);
                }
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        /// <summary>
        /// Co dong dat vuot ma chua xac nhan canh bao: Success = false, Data.OverWarnings la danh sach canh bao, khong luu
        /// </summary>
        [Logger]
        public ApiResultObject<HisSupplyOrderConfirmResultSDO> Confirm(HisSupplyOrderConfirmSDO data)
        {
            ApiResultObject<HisSupplyOrderConfirmResultSDO> result = new ApiResultObject<HisSupplyOrderConfirmResultSDO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HisSupplyOrderConfirmResultSDO resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisSupplyOrderConfirm(param).Run(data, ref resultData);
                }
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        [Logger]
        public ApiResultObject<HisSupplyOrderResultSDO> Cancel(HisSupplyOrderCancelSDO data)
        {
            ApiResultObject<HisSupplyOrderResultSDO> result = new ApiResultObject<HisSupplyOrderResultSDO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HisSupplyOrderResultSDO resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisSupplyOrderCancel(param).Run(data, ref resultData);
                }
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        [Logger]
        public ApiResultObject<bool> DeleteDraft(HisSupplyOrderVersionSDO data)
        {
            ApiResultObject<bool> result = new ApiResultObject<bool>(false);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                bool resultData = false;
                if (valid)
                {
                    resultData = new HisSupplyOrderDeleteDraft(param).Run(data);
                }
                result = this.PackSingleResult(resultData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        [Logger]
        public ApiResultObject<HisSupplyOrderResultSDO> SendMail(HisSupplyOrderSendMailSDO data)
        {
            ApiResultObject<HisSupplyOrderResultSDO> result = new ApiResultObject<HisSupplyOrderResultSDO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HisSupplyOrderResultSDO resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisSupplyOrderSendMail(param).Run(data, ref resultData);
                }
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }
    }
}
