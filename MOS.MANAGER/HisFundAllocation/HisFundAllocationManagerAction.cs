using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;

namespace MOS.MANAGER.HisFundAllocation
{
    public partial class HisFundAllocationManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<HisFundAllocationDetailSDO> GetDetail(long treatmentId)
        {
            ApiResultObject<HisFundAllocationDetailSDO> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HisFundAllocationDetailSDO resultData = null;
                if (valid)
                {
                    resultData = new HisFundAllocationGetDetail(param).Run(treatmentId);
                }
                result = this.PackSingleResult(resultData);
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
        public ApiResultObject<V_HIS_FUND_ALLOCATION> Save(HisFundAllocationSaveSDO data)
        {
            ApiResultObject<V_HIS_FUND_ALLOCATION> result = new ApiResultObject<V_HIS_FUND_ALLOCATION>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                V_HIS_FUND_ALLOCATION resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisFundAllocationSave(param).Run(data, ref resultData);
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
        public ApiResultObject<V_HIS_FUND_ALLOCATION> Finish(HisFundAllocationActionSDO data)
        {
            ApiResultObject<V_HIS_FUND_ALLOCATION> result = new ApiResultObject<V_HIS_FUND_ALLOCATION>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                V_HIS_FUND_ALLOCATION resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisFundAllocationFinish(param).Run(data, ref resultData);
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
        public ApiResultObject<V_HIS_FUND_ALLOCATION> Reopen(HisFundAllocationActionSDO data)
        {
            ApiResultObject<V_HIS_FUND_ALLOCATION> result = new ApiResultObject<V_HIS_FUND_ALLOCATION>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                V_HIS_FUND_ALLOCATION resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisFundAllocationReopen(param).Run(data, ref resultData);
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
        public ApiResultObject<V_HIS_FUND_ALLOCATION> Cancel(HisFundAllocationActionSDO data)
        {
            ApiResultObject<V_HIS_FUND_ALLOCATION> result = new ApiResultObject<V_HIS_FUND_ALLOCATION>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                V_HIS_FUND_ALLOCATION resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisFundAllocationCancel(param).Run(data, ref resultData);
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
