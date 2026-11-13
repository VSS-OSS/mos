using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisBankOauth
{
    public partial class HisBankOauthManager : BusinessBase
    {
        public HisBankOauthManager()
            : base()
        {

        }
        
        public HisBankOauthManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_BANK_OAUTH>> Get(HisBankOauthFilterQuery filter)
        {
            ApiResultObject<List<HIS_BANK_OAUTH>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_BANK_OAUTH> resultData = null;
                if (valid)
                {
                    resultData = new HisBankOauthGet(param).Get(filter);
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
        public ApiResultObject<HIS_BANK_OAUTH> Create(HIS_BANK_OAUTH data)
        {
            ApiResultObject<HIS_BANK_OAUTH> result = new ApiResultObject<HIS_BANK_OAUTH>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_BANK_OAUTH resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisBankOauthCreate(param).Create(data);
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
        public ApiResultObject<HIS_BANK_OAUTH> Update(HIS_BANK_OAUTH data)
        {
            ApiResultObject<HIS_BANK_OAUTH> result = new ApiResultObject<HIS_BANK_OAUTH>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_BANK_OAUTH resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisBankOauthUpdate(param).Update(data);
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
        public ApiResultObject<HIS_BANK_OAUTH> ChangeLock(long id)
        {
            ApiResultObject<HIS_BANK_OAUTH> result = new ApiResultObject<HIS_BANK_OAUTH>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_BANK_OAUTH resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisBankOauthLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_BANK_OAUTH> Lock(long id)
        {
            ApiResultObject<HIS_BANK_OAUTH> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_BANK_OAUTH resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisBankOauthLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_BANK_OAUTH> Unlock(long id)
        {
            ApiResultObject<HIS_BANK_OAUTH> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_BANK_OAUTH resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisBankOauthLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisBankOauthTruncate(param).Truncate(id);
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
