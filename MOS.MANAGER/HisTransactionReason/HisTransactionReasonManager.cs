using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTransactionReason
{
    public partial class HisTransactionReasonManager : BusinessBase
    {
        public HisTransactionReasonManager()
            : base()
        {

        }
        
        public HisTransactionReasonManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_TRANSACTION_REASON>> Get(HisTransactionReasonFilterQuery filter)
        {
            ApiResultObject<List<HIS_TRANSACTION_REASON>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_TRANSACTION_REASON> resultData = null;
                if (valid)
                {
                    resultData = new HisTransactionReasonGet(param).Get(filter);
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
        public ApiResultObject<HIS_TRANSACTION_REASON> Create(HIS_TRANSACTION_REASON data)
        {
            ApiResultObject<HIS_TRANSACTION_REASON> result = new ApiResultObject<HIS_TRANSACTION_REASON>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_TRANSACTION_REASON resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisTransactionReasonCreate(param).Create(data);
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
        public ApiResultObject<HIS_TRANSACTION_REASON> Update(HIS_TRANSACTION_REASON data)
        {
            ApiResultObject<HIS_TRANSACTION_REASON> result = new ApiResultObject<HIS_TRANSACTION_REASON>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_TRANSACTION_REASON resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisTransactionReasonUpdate(param).Update(data);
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
        public ApiResultObject<HIS_TRANSACTION_REASON> ChangeLock(long id)
        {
            ApiResultObject<HIS_TRANSACTION_REASON> result = new ApiResultObject<HIS_TRANSACTION_REASON>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_TRANSACTION_REASON resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisTransactionReasonLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_TRANSACTION_REASON> Lock(long id)
        {
            ApiResultObject<HIS_TRANSACTION_REASON> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_TRANSACTION_REASON resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisTransactionReasonLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_TRANSACTION_REASON> Unlock(long id)
        {
            ApiResultObject<HIS_TRANSACTION_REASON> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_TRANSACTION_REASON resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisTransactionReasonLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisTransactionReasonTruncate(param).Truncate(id);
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
