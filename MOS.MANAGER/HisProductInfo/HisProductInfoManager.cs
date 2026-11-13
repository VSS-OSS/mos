using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisProductInfo
{
    public partial class HisProductInfoManager : BusinessBase
    {
        public HisProductInfoManager()
            : base()
        {

        }
        
        public HisProductInfoManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_PRODUCT_INFO>> Get(HisProductInfoFilterQuery filter)
        {
            ApiResultObject<List<HIS_PRODUCT_INFO>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_PRODUCT_INFO> resultData = null;
                if (valid)
                {
                    resultData = new HisProductInfoGet(param).Get(filter);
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
        public ApiResultObject<HIS_PRODUCT_INFO> Create(HIS_PRODUCT_INFO data)
        {
            ApiResultObject<HIS_PRODUCT_INFO> result = new ApiResultObject<HIS_PRODUCT_INFO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_PRODUCT_INFO resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisProductInfoCreate(param).Create(data);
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
        public ApiResultObject<HIS_PRODUCT_INFO> Update(HIS_PRODUCT_INFO data)
        {
            ApiResultObject<HIS_PRODUCT_INFO> result = new ApiResultObject<HIS_PRODUCT_INFO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_PRODUCT_INFO resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisProductInfoUpdate(param).Update(data);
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
        public ApiResultObject<HIS_PRODUCT_INFO> ChangeLock(long id)
        {
            ApiResultObject<HIS_PRODUCT_INFO> result = new ApiResultObject<HIS_PRODUCT_INFO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_PRODUCT_INFO resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisProductInfoLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_PRODUCT_INFO> Lock(long id)
        {
            ApiResultObject<HIS_PRODUCT_INFO> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_PRODUCT_INFO resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisProductInfoLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_PRODUCT_INFO> Unlock(long id)
        {
            ApiResultObject<HIS_PRODUCT_INFO> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_PRODUCT_INFO resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisProductInfoLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisProductInfoTruncate(param).Truncate(id);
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
