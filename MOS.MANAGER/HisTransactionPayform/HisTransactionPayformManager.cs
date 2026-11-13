using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTransactionPayform
{
    public partial class HisTransactionPayformManager : BusinessBase
    {
        public HisTransactionPayformManager()
            : base()
        {

        }
        
        public HisTransactionPayformManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_TRANSACTION_PAYFORM>> Get(HisTransactionPayformFilterQuery filter)
        {
            ApiResultObject<List<HIS_TRANSACTION_PAYFORM>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_TRANSACTION_PAYFORM> resultData = null;
                if (valid)
                {
                    resultData = new HisTransactionPayformGet(param).Get(filter);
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
        public ApiResultObject<HIS_TRANSACTION_PAYFORM> Create(HIS_TRANSACTION_PAYFORM data)
        {
            ApiResultObject<HIS_TRANSACTION_PAYFORM> result = new ApiResultObject<HIS_TRANSACTION_PAYFORM>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_TRANSACTION_PAYFORM resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisTransactionPayformCreate(param).Create(data);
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
        public ApiResultObject<HIS_TRANSACTION_PAYFORM> Update(HIS_TRANSACTION_PAYFORM data)
        {
            ApiResultObject<HIS_TRANSACTION_PAYFORM> result = new ApiResultObject<HIS_TRANSACTION_PAYFORM>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_TRANSACTION_PAYFORM resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisTransactionPayformUpdate(param).Update(data);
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
        public ApiResultObject<HIS_TRANSACTION_PAYFORM> ChangeLock(long id)
        {
            ApiResultObject<HIS_TRANSACTION_PAYFORM> result = new ApiResultObject<HIS_TRANSACTION_PAYFORM>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_TRANSACTION_PAYFORM resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisTransactionPayformLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_TRANSACTION_PAYFORM> Lock(long id)
        {
            ApiResultObject<HIS_TRANSACTION_PAYFORM> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_TRANSACTION_PAYFORM resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisTransactionPayformLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_TRANSACTION_PAYFORM> Unlock(long id)
        {
            ApiResultObject<HIS_TRANSACTION_PAYFORM> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_TRANSACTION_PAYFORM resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisTransactionPayformLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisTransactionPayformTruncate(param).Truncate(id);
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
