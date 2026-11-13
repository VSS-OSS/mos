using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisFundAllocationDt
{
    public partial class HisFundAllocationDtManager : BusinessBase
    {
        public HisFundAllocationDtManager()
            : base()
        {

        }
        
        public HisFundAllocationDtManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_FUND_ALLOCATION_DT>> Get(HisFundAllocationDtFilterQuery filter)
        {
            ApiResultObject<List<HIS_FUND_ALLOCATION_DT>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_FUND_ALLOCATION_DT> resultData = null;
                if (valid)
                {
                    resultData = new HisFundAllocationDtGet(param).Get(filter);
                }
                result = this.PackSuccess(resultData);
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
        public ApiResultObject<HIS_FUND_ALLOCATION_DT> Create(HIS_FUND_ALLOCATION_DT data)
        {
            ApiResultObject<HIS_FUND_ALLOCATION_DT> result = new ApiResultObject<HIS_FUND_ALLOCATION_DT>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_FUND_ALLOCATION_DT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisFundAllocationDtCreate(param).Create(data);
                    resultData = isSuccess ? data : null;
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
        public ApiResultObject<HIS_FUND_ALLOCATION_DT> Update(HIS_FUND_ALLOCATION_DT data)
        {
            ApiResultObject<HIS_FUND_ALLOCATION_DT> result = new ApiResultObject<HIS_FUND_ALLOCATION_DT>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_FUND_ALLOCATION_DT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisFundAllocationDtUpdate(param).Update(data);
                    resultData = isSuccess ? data : null;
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
        public ApiResultObject<HIS_FUND_ALLOCATION_DT> ChangeLock(long id)
        {
            ApiResultObject<HIS_FUND_ALLOCATION_DT> result = new ApiResultObject<HIS_FUND_ALLOCATION_DT>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_FUND_ALLOCATION_DT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisFundAllocationDtLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_FUND_ALLOCATION_DT> Lock(long id)
        {
            ApiResultObject<HIS_FUND_ALLOCATION_DT> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_FUND_ALLOCATION_DT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisFundAllocationDtLock(param).Lock(id, ref resultData);
                }
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
            }

            return result;
        }
		
		[Logger]
        public ApiResultObject<HIS_FUND_ALLOCATION_DT> Unlock(long id)
        {
            ApiResultObject<HIS_FUND_ALLOCATION_DT> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_FUND_ALLOCATION_DT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisFundAllocationDtLock(param).Unlock(id, ref resultData);
                }
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
            }

            return result;
        }

		[Logger]
        public ApiResultObject<bool> Delete(long id)
        {
            ApiResultObject<bool> result = new ApiResultObject<bool>(false);

            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                bool resultData = false;
                if (valid)
                {
                    resultData = new HisFundAllocationDtTruncate(param).Truncate(id);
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
    }
}
