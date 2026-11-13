using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisKskUnderSix
{
    public partial class HisKskUnderSixManager : BusinessBase
    {
        public HisKskUnderSixManager()
            : base()
        {

        }
        
        public HisKskUnderSixManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_KSK_UNDER_SIX>> Get(HisKskUnderSixFilterQuery filter)
        {
            ApiResultObject<List<HIS_KSK_UNDER_SIX>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_KSK_UNDER_SIX> resultData = null;
                if (valid)
                {
                    resultData = new HisKskUnderSixGet(param).Get(filter);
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
        public ApiResultObject<HIS_KSK_UNDER_SIX> Create(HIS_KSK_UNDER_SIX data)
        {
            ApiResultObject<HIS_KSK_UNDER_SIX> result = new ApiResultObject<HIS_KSK_UNDER_SIX>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_KSK_UNDER_SIX resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisKskUnderSixCreate(param).Create(data);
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
        public ApiResultObject<HIS_KSK_UNDER_SIX> Update(HIS_KSK_UNDER_SIX data)
        {
            ApiResultObject<HIS_KSK_UNDER_SIX> result = new ApiResultObject<HIS_KSK_UNDER_SIX>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_KSK_UNDER_SIX resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisKskUnderSixUpdate(param).Update(data);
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
        public ApiResultObject<HIS_KSK_UNDER_SIX> ChangeLock(long id)
        {
            ApiResultObject<HIS_KSK_UNDER_SIX> result = new ApiResultObject<HIS_KSK_UNDER_SIX>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_KSK_UNDER_SIX resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisKskUnderSixLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_KSK_UNDER_SIX> Lock(long id)
        {
            ApiResultObject<HIS_KSK_UNDER_SIX> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_KSK_UNDER_SIX resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisKskUnderSixLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_KSK_UNDER_SIX> Unlock(long id)
        {
            ApiResultObject<HIS_KSK_UNDER_SIX> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_KSK_UNDER_SIX resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisKskUnderSixLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisKskUnderSixTruncate(param).Truncate(id);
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
