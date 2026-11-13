using Inventec.Core;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisAnticipate
{
    /// <summary>
    /// Cac api quy trinh cung ung cua phieu du tru
    /// </summary>
    public partial class HisAnticipateManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<HisAnticipateSupplyResultSDO> SupplySave(HisAnticipateSupplySaveSDO data)
        {
            ApiResultObject<HisAnticipateSupplyResultSDO> result = new ApiResultObject<HisAnticipateSupplyResultSDO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HisAnticipateSupplyResultSDO resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisAnticipateSupplySave(param).Run(data, ref resultData);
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
        public ApiResultObject<HisAnticipateSupplyResultSDO> SupplySubmit(HisAnticipateSupplyActionSDO data)
        {
            ApiResultObject<HisAnticipateSupplyResultSDO> result = new ApiResultObject<HisAnticipateSupplyResultSDO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HisAnticipateSupplyResultSDO resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisAnticipateSupplySubmit(param).Run(data, ref resultData);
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
        public ApiResultObject<HisAnticipateSupplyResultSDO> SupplyPharmacyConfirm(HisAnticipateSupplyActionSDO data)
        {
            ApiResultObject<HisAnticipateSupplyResultSDO> result = new ApiResultObject<HisAnticipateSupplyResultSDO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HisAnticipateSupplyResultSDO resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisAnticipateSupplyPharmacyConfirm(param).Run(data, ref resultData);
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
        public ApiResultObject<HisAnticipateSupplyResultSDO> SupplyApprove(HisAnticipateSupplyApproveSDO data)
        {
            ApiResultObject<HisAnticipateSupplyResultSDO> result = new ApiResultObject<HisAnticipateSupplyResultSDO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HisAnticipateSupplyResultSDO resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisAnticipateSupplyApprove(param).Run(data, ref resultData);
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
        public ApiResultObject<HisAnticipateSupplyResultSDO> SupplyReturn(HisAnticipateSupplyReturnSDO data)
        {
            ApiResultObject<HisAnticipateSupplyResultSDO> result = new ApiResultObject<HisAnticipateSupplyResultSDO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HisAnticipateSupplyResultSDO resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisAnticipateSupplyReturn(param).Run(data, ref resultData);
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
        public ApiResultObject<List<HisAnticipateSupplyReferenceSDO>> GetSupplyReference(HisAnticipateSupplyReferenceFilter filter)
        {
            ApiResultObject<List<HisAnticipateSupplyReferenceSDO>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HisAnticipateSupplyReferenceSDO> resultData = null;
                if (valid)
                {
                    resultData = new HisAnticipateSupplyReference(param).Run(filter);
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
    }
}
