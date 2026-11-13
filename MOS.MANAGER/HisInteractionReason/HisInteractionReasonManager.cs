using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisInteractionReason
{
    public partial class HisInteractionReasonManager : BusinessBase
    {
        public HisInteractionReasonManager()
            : base()
        {

        }
        
        public HisInteractionReasonManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_INTERACTION_REASON>> Get(HisInteractionReasonFilterQuery filter)
        {
            ApiResultObject<List<HIS_INTERACTION_REASON>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_INTERACTION_REASON> resultData = null;
                if (valid)
                {
                    resultData = new HisInteractionReasonGet(param).Get(filter);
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
        public ApiResultObject<HIS_INTERACTION_REASON> Create(HIS_INTERACTION_REASON data)
        {
            ApiResultObject<HIS_INTERACTION_REASON> result = new ApiResultObject<HIS_INTERACTION_REASON>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_INTERACTION_REASON resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisInteractionReasonCreate(param).Create(data);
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
        public ApiResultObject<HIS_INTERACTION_REASON> Update(HIS_INTERACTION_REASON data)
        {
            ApiResultObject<HIS_INTERACTION_REASON> result = new ApiResultObject<HIS_INTERACTION_REASON>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_INTERACTION_REASON resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisInteractionReasonUpdate(param).Update(data);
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
        public ApiResultObject<HIS_INTERACTION_REASON> ChangeLock(long id)
        {
            ApiResultObject<HIS_INTERACTION_REASON> result = new ApiResultObject<HIS_INTERACTION_REASON>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_INTERACTION_REASON resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisInteractionReasonLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_INTERACTION_REASON> Lock(long id)
        {
            ApiResultObject<HIS_INTERACTION_REASON> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_INTERACTION_REASON resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisInteractionReasonLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_INTERACTION_REASON> Unlock(long id)
        {
            ApiResultObject<HIS_INTERACTION_REASON> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_INTERACTION_REASON resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisInteractionReasonLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisInteractionReasonTruncate(param).Truncate(id);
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
