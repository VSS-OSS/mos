using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisHolidayPolicies
{
    public partial class HisHolidayPoliciesManager : BusinessBase
    {
        public HisHolidayPoliciesManager()
            : base()
        {

        }
        
        public HisHolidayPoliciesManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_HOLIDAY_POLICIES>> Get(HisHolidayPoliciesFilterQuery filter)
        {
            ApiResultObject<List<HIS_HOLIDAY_POLICIES>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_HOLIDAY_POLICIES> resultData = null;
                if (valid)
                {
                    resultData = new HisHolidayPoliciesGet(param).Get(filter);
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
        public ApiResultObject<HIS_HOLIDAY_POLICIES> Create(HIS_HOLIDAY_POLICIES data)
        {
            ApiResultObject<HIS_HOLIDAY_POLICIES> result = new ApiResultObject<HIS_HOLIDAY_POLICIES>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_HOLIDAY_POLICIES resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisHolidayPoliciesCreate(param).Create(data);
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
        public ApiResultObject<HIS_HOLIDAY_POLICIES> Update(HIS_HOLIDAY_POLICIES data)
        {
            ApiResultObject<HIS_HOLIDAY_POLICIES> result = new ApiResultObject<HIS_HOLIDAY_POLICIES>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_HOLIDAY_POLICIES resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisHolidayPoliciesUpdate(param).Update(data);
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
        public ApiResultObject<HIS_HOLIDAY_POLICIES> ChangeLock(long id)
        {
            ApiResultObject<HIS_HOLIDAY_POLICIES> result = new ApiResultObject<HIS_HOLIDAY_POLICIES>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_HOLIDAY_POLICIES resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisHolidayPoliciesLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_HOLIDAY_POLICIES> Lock(long id)
        {
            ApiResultObject<HIS_HOLIDAY_POLICIES> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_HOLIDAY_POLICIES resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisHolidayPoliciesLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_HOLIDAY_POLICIES> Unlock(long id)
        {
            ApiResultObject<HIS_HOLIDAY_POLICIES> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_HOLIDAY_POLICIES resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisHolidayPoliciesLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisHolidayPoliciesTruncate(param).Truncate(id);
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
