using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTransactionDiscount
{
    public partial class HisTransactionDiscountManager : BusinessBase
    {
        public HisTransactionDiscountManager()
            : base()
        {

        }
        
        public HisTransactionDiscountManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_TRANSACTION_DISCOUNT>> Get(HisTransactionDiscountFilterQuery filter)
        {
            ApiResultObject<List<HIS_TRANSACTION_DISCOUNT>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_TRANSACTION_DISCOUNT> resultData = null;
                if (valid)
                {
                    resultData = new HisTransactionDiscountGet(param).Get(filter);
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
        public ApiResultObject<HIS_TRANSACTION_DISCOUNT> Create(HIS_TRANSACTION_DISCOUNT data)
        {
            ApiResultObject<HIS_TRANSACTION_DISCOUNT> result = new ApiResultObject<HIS_TRANSACTION_DISCOUNT>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_TRANSACTION_DISCOUNT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisTransactionDiscountCreate(param).Create(data);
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
        public ApiResultObject<HIS_TRANSACTION_DISCOUNT> Update(HIS_TRANSACTION_DISCOUNT data)
        {
            ApiResultObject<HIS_TRANSACTION_DISCOUNT> result = new ApiResultObject<HIS_TRANSACTION_DISCOUNT>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_TRANSACTION_DISCOUNT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisTransactionDiscountUpdate(param).Update(data);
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
        public ApiResultObject<HIS_TRANSACTION_DISCOUNT> ChangeLock(long id)
        {
            ApiResultObject<HIS_TRANSACTION_DISCOUNT> result = new ApiResultObject<HIS_TRANSACTION_DISCOUNT>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_TRANSACTION_DISCOUNT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisTransactionDiscountLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_TRANSACTION_DISCOUNT> Lock(long id)
        {
            ApiResultObject<HIS_TRANSACTION_DISCOUNT> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_TRANSACTION_DISCOUNT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisTransactionDiscountLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_TRANSACTION_DISCOUNT> Unlock(long id)
        {
            ApiResultObject<HIS_TRANSACTION_DISCOUNT> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_TRANSACTION_DISCOUNT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisTransactionDiscountLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisTransactionDiscountTruncate(param).Truncate(id);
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
