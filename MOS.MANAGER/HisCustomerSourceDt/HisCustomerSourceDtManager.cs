using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisCustomerSourceDt
{
    public partial class HisCustomerSourceDtManager : BusinessBase
    {
        public HisCustomerSourceDtManager()
            : base()
        {

        }
        
        public HisCustomerSourceDtManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_CUSTOMER_SOURCE_DT>> Get(HisCustomerSourceDtFilterQuery filter)
        {
            ApiResultObject<List<HIS_CUSTOMER_SOURCE_DT>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_CUSTOMER_SOURCE_DT> resultData = null;
                if (valid)
                {
                    resultData = new HisCustomerSourceDtGet(param).Get(filter);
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
        public ApiResultObject<HIS_CUSTOMER_SOURCE_DT> Create(HIS_CUSTOMER_SOURCE_DT data)
        {
            ApiResultObject<HIS_CUSTOMER_SOURCE_DT> result = new ApiResultObject<HIS_CUSTOMER_SOURCE_DT>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_CUSTOMER_SOURCE_DT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisCustomerSourceDtCreate(param).Create(data);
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
        public ApiResultObject<HIS_CUSTOMER_SOURCE_DT> Update(HIS_CUSTOMER_SOURCE_DT data)
        {
            ApiResultObject<HIS_CUSTOMER_SOURCE_DT> result = new ApiResultObject<HIS_CUSTOMER_SOURCE_DT>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_CUSTOMER_SOURCE_DT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisCustomerSourceDtUpdate(param).Update(data);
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
        public ApiResultObject<HIS_CUSTOMER_SOURCE_DT> ChangeLock(long id)
        {
            ApiResultObject<HIS_CUSTOMER_SOURCE_DT> result = new ApiResultObject<HIS_CUSTOMER_SOURCE_DT>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_CUSTOMER_SOURCE_DT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisCustomerSourceDtLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_CUSTOMER_SOURCE_DT> Lock(long id)
        {
            ApiResultObject<HIS_CUSTOMER_SOURCE_DT> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_CUSTOMER_SOURCE_DT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisCustomerSourceDtLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_CUSTOMER_SOURCE_DT> Unlock(long id)
        {
            ApiResultObject<HIS_CUSTOMER_SOURCE_DT> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_CUSTOMER_SOURCE_DT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisCustomerSourceDtLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisCustomerSourceDtTruncate(param).Truncate(id);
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
