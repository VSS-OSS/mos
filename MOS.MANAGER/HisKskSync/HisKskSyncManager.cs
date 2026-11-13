using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisKskSync
{
    public partial class HisKskSyncManager : BusinessBase
    {
        public HisKskSyncManager()
            : base()
        {

        }
        
        public HisKskSyncManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_KSK_SYNC>> Get(HisKskSyncFilterQuery filter)
        {
            ApiResultObject<List<HIS_KSK_SYNC>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_KSK_SYNC> resultData = null;
                if (valid)
                {
                    resultData = new HisKskSyncGet(param).Get(filter);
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
        public ApiResultObject<HIS_KSK_SYNC> Create(HIS_KSK_SYNC data)
        {
            ApiResultObject<HIS_KSK_SYNC> result = new ApiResultObject<HIS_KSK_SYNC>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_KSK_SYNC resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisKskSyncCreate(param).Create(data);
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
        public ApiResultObject<HIS_KSK_SYNC> Update(HIS_KSK_SYNC data)
        {
            ApiResultObject<HIS_KSK_SYNC> result = new ApiResultObject<HIS_KSK_SYNC>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_KSK_SYNC resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisKskSyncUpdate(param).Update(data);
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
        public ApiResultObject<HIS_KSK_SYNC> ChangeLock(long id)
        {
            ApiResultObject<HIS_KSK_SYNC> result = new ApiResultObject<HIS_KSK_SYNC>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_KSK_SYNC resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisKskSyncLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_KSK_SYNC> Lock(long id)
        {
            ApiResultObject<HIS_KSK_SYNC> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_KSK_SYNC resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisKskSyncLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_KSK_SYNC> Unlock(long id)
        {
            ApiResultObject<HIS_KSK_SYNC> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_KSK_SYNC resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisKskSyncLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisKskSyncTruncate(param).Truncate(id);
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
