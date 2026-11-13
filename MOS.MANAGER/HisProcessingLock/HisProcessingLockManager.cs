using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisProcessingLock
{
    public partial class HisProcessingLockManager : BusinessBase
    {
        public HisProcessingLockManager()
            : base()
        {

        }
        
        public HisProcessingLockManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_PROCESSING_LOCK>> Get(HisProcessingLockFilterQuery filter)
        {
            ApiResultObject<List<HIS_PROCESSING_LOCK>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_PROCESSING_LOCK> resultData = null;
                if (valid)
                {
                    resultData = new HisProcessingLockGet(param).Get(filter);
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
        public ApiResultObject<HIS_PROCESSING_LOCK> Create(HIS_PROCESSING_LOCK data)
        {
            ApiResultObject<HIS_PROCESSING_LOCK> result = new ApiResultObject<HIS_PROCESSING_LOCK>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_PROCESSING_LOCK resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisProcessingLockCreate(param).Create(data);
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
        public ApiResultObject<HIS_PROCESSING_LOCK> Update(HIS_PROCESSING_LOCK data)
        {
            ApiResultObject<HIS_PROCESSING_LOCK> result = new ApiResultObject<HIS_PROCESSING_LOCK>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_PROCESSING_LOCK resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisProcessingLockUpdate(param).Update(data);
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
        public ApiResultObject<HIS_PROCESSING_LOCK> ChangeLock(long id)
        {
            ApiResultObject<HIS_PROCESSING_LOCK> result = new ApiResultObject<HIS_PROCESSING_LOCK>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_PROCESSING_LOCK resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisProcessingLockLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_PROCESSING_LOCK> Lock(long id)
        {
            ApiResultObject<HIS_PROCESSING_LOCK> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_PROCESSING_LOCK resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisProcessingLockLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_PROCESSING_LOCK> Unlock(long id)
        {
            ApiResultObject<HIS_PROCESSING_LOCK> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_PROCESSING_LOCK resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisProcessingLockLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisProcessingLockTruncate(param).Truncate(id);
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
