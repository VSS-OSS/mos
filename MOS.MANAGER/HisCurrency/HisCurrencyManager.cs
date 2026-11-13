using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisCurrency
{
    public partial class HisCurrencyManager : BusinessBase
    {
        public HisCurrencyManager()
            : base()
        {

        }
        
        public HisCurrencyManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_CURRENCY>> Get(HisCurrencyFilterQuery filter)
        {
            ApiResultObject<List<HIS_CURRENCY>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_CURRENCY> resultData = null;
                if (valid)
                {
                    resultData = new HisCurrencyGet(param).Get(filter);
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
        public ApiResultObject<HIS_CURRENCY> Create(HIS_CURRENCY data)
        {
            ApiResultObject<HIS_CURRENCY> result = new ApiResultObject<HIS_CURRENCY>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_CURRENCY resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisCurrencyCreate(param).Create(data);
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
        public ApiResultObject<HIS_CURRENCY> Update(HIS_CURRENCY data)
        {
            ApiResultObject<HIS_CURRENCY> result = new ApiResultObject<HIS_CURRENCY>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_CURRENCY resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisCurrencyUpdate(param).Update(data);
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
        public ApiResultObject<HIS_CURRENCY> ChangeLock(long id)
        {
            ApiResultObject<HIS_CURRENCY> result = new ApiResultObject<HIS_CURRENCY>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_CURRENCY resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisCurrencyLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_CURRENCY> Lock(long id)
        {
            ApiResultObject<HIS_CURRENCY> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_CURRENCY resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisCurrencyLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_CURRENCY> Unlock(long id)
        {
            ApiResultObject<HIS_CURRENCY> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_CURRENCY resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisCurrencyLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisCurrencyTruncate(param).Truncate(id);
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
