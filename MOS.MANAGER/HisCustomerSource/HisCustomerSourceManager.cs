using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisCustomerSource
{
    public partial class HisCustomerSourceManager : BusinessBase
    {
        public HisCustomerSourceManager()
            : base()
        {

        }
        
        public HisCustomerSourceManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_CUSTOMER_SOURCE>> Get(HisCustomerSourceFilterQuery filter)
        {
            ApiResultObject<List<HIS_CUSTOMER_SOURCE>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_CUSTOMER_SOURCE> resultData = null;
                if (valid)
                {
                    resultData = new HisCustomerSourceGet(param).Get(filter);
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
        public ApiResultObject<HIS_CUSTOMER_SOURCE> Create(HIS_CUSTOMER_SOURCE data)
        {
            ApiResultObject<HIS_CUSTOMER_SOURCE> result = new ApiResultObject<HIS_CUSTOMER_SOURCE>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_CUSTOMER_SOURCE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisCustomerSourceCreate(param).Create(data);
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
        public ApiResultObject<HIS_CUSTOMER_SOURCE> Update(HIS_CUSTOMER_SOURCE data)
        {
            ApiResultObject<HIS_CUSTOMER_SOURCE> result = new ApiResultObject<HIS_CUSTOMER_SOURCE>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_CUSTOMER_SOURCE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisCustomerSourceUpdate(param).Update(data);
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
        public ApiResultObject<HIS_CUSTOMER_SOURCE> ChangeLock(long id)
        {
            ApiResultObject<HIS_CUSTOMER_SOURCE> result = new ApiResultObject<HIS_CUSTOMER_SOURCE>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_CUSTOMER_SOURCE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisCustomerSourceLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_CUSTOMER_SOURCE> Lock(long id)
        {
            ApiResultObject<HIS_CUSTOMER_SOURCE> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_CUSTOMER_SOURCE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisCustomerSourceLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_CUSTOMER_SOURCE> Unlock(long id)
        {
            ApiResultObject<HIS_CUSTOMER_SOURCE> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_CUSTOMER_SOURCE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisCustomerSourceLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisCustomerSourceTruncate(param).Truncate(id);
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
