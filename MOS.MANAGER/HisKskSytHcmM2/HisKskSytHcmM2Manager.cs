using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisKskSytHcmM2
{
    public partial class HisKskSytHcmM2Manager : BusinessBase
    {
        public HisKskSytHcmM2Manager()
            : base()
        {

        }
        
        public HisKskSytHcmM2Manager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_KSK_SYT_HCM_M2>> Get(HisKskSytHcmM2FilterQuery filter)
        {
            ApiResultObject<List<HIS_KSK_SYT_HCM_M2>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_KSK_SYT_HCM_M2> resultData = null;
                if (valid)
                {
                    resultData = new HisKskSytHcmM2Get(param).Get(filter);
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
        public ApiResultObject<HIS_KSK_SYT_HCM_M2> Create(HIS_KSK_SYT_HCM_M2 data)
        {
            ApiResultObject<HIS_KSK_SYT_HCM_M2> result = new ApiResultObject<HIS_KSK_SYT_HCM_M2>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_KSK_SYT_HCM_M2 resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisKskSytHcmM2Create(param).Create(data);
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
        public ApiResultObject<HIS_KSK_SYT_HCM_M2> Update(HIS_KSK_SYT_HCM_M2 data)
        {
            ApiResultObject<HIS_KSK_SYT_HCM_M2> result = new ApiResultObject<HIS_KSK_SYT_HCM_M2>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_KSK_SYT_HCM_M2 resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisKskSytHcmM2Update(param).Update(data);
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
        public ApiResultObject<HIS_KSK_SYT_HCM_M2> ChangeLock(long id)
        {
            ApiResultObject<HIS_KSK_SYT_HCM_M2> result = new ApiResultObject<HIS_KSK_SYT_HCM_M2>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_KSK_SYT_HCM_M2 resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisKskSytHcmM2Lock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_KSK_SYT_HCM_M2> Lock(long id)
        {
            ApiResultObject<HIS_KSK_SYT_HCM_M2> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_KSK_SYT_HCM_M2 resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisKskSytHcmM2Lock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_KSK_SYT_HCM_M2> Unlock(long id)
        {
            ApiResultObject<HIS_KSK_SYT_HCM_M2> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_KSK_SYT_HCM_M2 resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisKskSytHcmM2Lock(param).Unlock(id, ref resultData);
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
                    resultData = new HisKskSytHcmM2Truncate(param).Truncate(id);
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
