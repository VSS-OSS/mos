using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisGfrAlertLog
{
    public partial class HisGfrAlertLogManager : BusinessBase
    {
        public HisGfrAlertLogManager()
            : base()
        {

        }
        
        public HisGfrAlertLogManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_GFR_ALERT_LOG>> Get(HisGfrAlertLogFilterQuery filter)
        {
            ApiResultObject<List<HIS_GFR_ALERT_LOG>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_GFR_ALERT_LOG> resultData = null;
                if (valid)
                {
                    resultData = new HisGfrAlertLogGet(param).Get(filter);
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
        public ApiResultObject<HIS_GFR_ALERT_LOG> Create(HIS_GFR_ALERT_LOG data)
        {
            ApiResultObject<HIS_GFR_ALERT_LOG> result = new ApiResultObject<HIS_GFR_ALERT_LOG>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_GFR_ALERT_LOG resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisGfrAlertLogCreate(param).Create(data);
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
        public ApiResultObject<HIS_GFR_ALERT_LOG> Update(HIS_GFR_ALERT_LOG data)
        {
            ApiResultObject<HIS_GFR_ALERT_LOG> result = new ApiResultObject<HIS_GFR_ALERT_LOG>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_GFR_ALERT_LOG resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisGfrAlertLogUpdate(param).Update(data);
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
        public ApiResultObject<HIS_GFR_ALERT_LOG> ChangeLock(long id)
        {
            ApiResultObject<HIS_GFR_ALERT_LOG> result = new ApiResultObject<HIS_GFR_ALERT_LOG>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_GFR_ALERT_LOG resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisGfrAlertLogLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_GFR_ALERT_LOG> Lock(long id)
        {
            ApiResultObject<HIS_GFR_ALERT_LOG> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_GFR_ALERT_LOG resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisGfrAlertLogLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_GFR_ALERT_LOG> Unlock(long id)
        {
            ApiResultObject<HIS_GFR_ALERT_LOG> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_GFR_ALERT_LOG resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisGfrAlertLogLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisGfrAlertLogTruncate(param).Truncate(id);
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
