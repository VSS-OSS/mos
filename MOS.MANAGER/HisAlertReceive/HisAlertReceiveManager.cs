using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisAlertReceive
{
    public partial class HisAlertReceiveManager : BusinessBase
    {
        public HisAlertReceiveManager()
            : base()
        {

        }
        
        public HisAlertReceiveManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_ALERT_RECEIVE>> Get(HisAlertReceiveFilterQuery filter)
        {
            ApiResultObject<List<HIS_ALERT_RECEIVE>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_ALERT_RECEIVE> resultData = null;
                if (valid)
                {
                    resultData = new HisAlertReceiveGet(param).Get(filter);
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
        public ApiResultObject<HIS_ALERT_RECEIVE> Create(HIS_ALERT_RECEIVE data)
        {
            ApiResultObject<HIS_ALERT_RECEIVE> result = new ApiResultObject<HIS_ALERT_RECEIVE>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_ALERT_RECEIVE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisAlertReceiveCreate(param).Create(data);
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
        public ApiResultObject<HIS_ALERT_RECEIVE> Update(HIS_ALERT_RECEIVE data)
        {
            ApiResultObject<HIS_ALERT_RECEIVE> result = new ApiResultObject<HIS_ALERT_RECEIVE>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_ALERT_RECEIVE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisAlertReceiveUpdate(param).Update(data);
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
        public ApiResultObject<HIS_ALERT_RECEIVE> ChangeLock(long id)
        {
            ApiResultObject<HIS_ALERT_RECEIVE> result = new ApiResultObject<HIS_ALERT_RECEIVE>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_ALERT_RECEIVE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisAlertReceiveLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_ALERT_RECEIVE> Lock(long id)
        {
            ApiResultObject<HIS_ALERT_RECEIVE> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_ALERT_RECEIVE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisAlertReceiveLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_ALERT_RECEIVE> Unlock(long id)
        {
            ApiResultObject<HIS_ALERT_RECEIVE> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_ALERT_RECEIVE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisAlertReceiveLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisAlertReceiveTruncate(param).Truncate(id);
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
