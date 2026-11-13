using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisKskSytHcm
{
    public partial class HisKskSytHcmManager : BusinessBase
    {
        public HisKskSytHcmManager()
            : base()
        {

        }
        
        public HisKskSytHcmManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_KSK_SYT_HCM>> Get(HisKskSytHcmFilterQuery filter)
        {
            ApiResultObject<List<HIS_KSK_SYT_HCM>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_KSK_SYT_HCM> resultData = null;
                if (valid)
                {
                    resultData = new HisKskSytHcmGet(param).Get(filter);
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
        public ApiResultObject<HIS_KSK_SYT_HCM> Create(HIS_KSK_SYT_HCM data)
        {
            ApiResultObject<HIS_KSK_SYT_HCM> result = new ApiResultObject<HIS_KSK_SYT_HCM>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_KSK_SYT_HCM resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisKskSytHcmCreate(param).Create(data);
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
        public ApiResultObject<HIS_KSK_SYT_HCM> Update(HIS_KSK_SYT_HCM data)
        {
            ApiResultObject<HIS_KSK_SYT_HCM> result = new ApiResultObject<HIS_KSK_SYT_HCM>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_KSK_SYT_HCM resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisKskSytHcmUpdate(param).Update(data);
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
        public ApiResultObject<HIS_KSK_SYT_HCM> ChangeLock(long id)
        {
            ApiResultObject<HIS_KSK_SYT_HCM> result = new ApiResultObject<HIS_KSK_SYT_HCM>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_KSK_SYT_HCM resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisKskSytHcmLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_KSK_SYT_HCM> Lock(long id)
        {
            ApiResultObject<HIS_KSK_SYT_HCM> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_KSK_SYT_HCM resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisKskSytHcmLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_KSK_SYT_HCM> Unlock(long id)
        {
            ApiResultObject<HIS_KSK_SYT_HCM> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_KSK_SYT_HCM resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisKskSytHcmLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisKskSytHcmTruncate(param).Truncate(id);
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
