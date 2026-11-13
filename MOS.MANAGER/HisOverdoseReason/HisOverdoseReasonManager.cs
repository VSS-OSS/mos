using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisOverdoseReason
{
    public partial class HisOverdoseReasonManager : BusinessBase
    {
        public HisOverdoseReasonManager()
            : base()
        {

        }
        
        public HisOverdoseReasonManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_OVERDOSE_REASON>> Get(HisOverdoseReasonFilterQuery filter)
        {
            ApiResultObject<List<HIS_OVERDOSE_REASON>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_OVERDOSE_REASON> resultData = null;
                if (valid)
                {
                    resultData = new HisOverdoseReasonGet(param).Get(filter);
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
        public ApiResultObject<HIS_OVERDOSE_REASON> Create(HIS_OVERDOSE_REASON data)
        {
            ApiResultObject<HIS_OVERDOSE_REASON> result = new ApiResultObject<HIS_OVERDOSE_REASON>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_OVERDOSE_REASON resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisOverdoseReasonCreate(param).Create(data);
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
        public ApiResultObject<HIS_OVERDOSE_REASON> Update(HIS_OVERDOSE_REASON data)
        {
            ApiResultObject<HIS_OVERDOSE_REASON> result = new ApiResultObject<HIS_OVERDOSE_REASON>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_OVERDOSE_REASON resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisOverdoseReasonUpdate(param).Update(data);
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
        public ApiResultObject<HIS_OVERDOSE_REASON> ChangeLock(long id)
        {
            ApiResultObject<HIS_OVERDOSE_REASON> result = new ApiResultObject<HIS_OVERDOSE_REASON>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_OVERDOSE_REASON resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisOverdoseReasonLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_OVERDOSE_REASON> Lock(long id)
        {
            ApiResultObject<HIS_OVERDOSE_REASON> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_OVERDOSE_REASON resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisOverdoseReasonLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_OVERDOSE_REASON> Unlock(long id)
        {
            ApiResultObject<HIS_OVERDOSE_REASON> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_OVERDOSE_REASON resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisOverdoseReasonLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisOverdoseReasonTruncate(param).Truncate(id);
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
