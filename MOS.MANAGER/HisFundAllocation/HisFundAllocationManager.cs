using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisFundAllocation
{
    public partial class HisFundAllocationManager : BusinessBase
    {
        public HisFundAllocationManager()
            : base()
        {

        }
        
        public HisFundAllocationManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_FUND_ALLOCATION>> Get(HisFundAllocationFilterQuery filter)
        {
            ApiResultObject<List<HIS_FUND_ALLOCATION>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_FUND_ALLOCATION> resultData = null;
                if (valid)
                {
                    resultData = new HisFundAllocationGet(param).Get(filter);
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
        public ApiResultObject<HIS_FUND_ALLOCATION> Create(HIS_FUND_ALLOCATION data)
        {
            ApiResultObject<HIS_FUND_ALLOCATION> result = new ApiResultObject<HIS_FUND_ALLOCATION>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_FUND_ALLOCATION resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisFundAllocationCreate(param).Create(data);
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
        public ApiResultObject<HIS_FUND_ALLOCATION> Update(HIS_FUND_ALLOCATION data)
        {
            ApiResultObject<HIS_FUND_ALLOCATION> result = new ApiResultObject<HIS_FUND_ALLOCATION>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_FUND_ALLOCATION resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisFundAllocationUpdate(param).Update(data);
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
        public ApiResultObject<HIS_FUND_ALLOCATION> ChangeLock(long id)
        {
            ApiResultObject<HIS_FUND_ALLOCATION> result = new ApiResultObject<HIS_FUND_ALLOCATION>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_FUND_ALLOCATION resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisFundAllocationLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_FUND_ALLOCATION> Lock(long id)
        {
            ApiResultObject<HIS_FUND_ALLOCATION> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_FUND_ALLOCATION resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisFundAllocationLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_FUND_ALLOCATION> Unlock(long id)
        {
            ApiResultObject<HIS_FUND_ALLOCATION> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_FUND_ALLOCATION resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisFundAllocationLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisFundAllocationTruncate(param).Truncate(id);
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
