using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSereServDiscount
{
    public partial class HisSereServDiscountManager : BusinessBase
    {
        public HisSereServDiscountManager()
            : base()
        {

        }
        
        public HisSereServDiscountManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_SERE_SERV_DISCOUNT>> Get(HisSereServDiscountFilterQuery filter)
        {
            ApiResultObject<List<HIS_SERE_SERV_DISCOUNT>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_SERE_SERV_DISCOUNT> resultData = null;
                if (valid)
                {
                    resultData = new HisSereServDiscountGet(param).Get(filter);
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
        public ApiResultObject<HIS_SERE_SERV_DISCOUNT> Create(HIS_SERE_SERV_DISCOUNT data)
        {
            ApiResultObject<HIS_SERE_SERV_DISCOUNT> result = new ApiResultObject<HIS_SERE_SERV_DISCOUNT>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_SERE_SERV_DISCOUNT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisSereServDiscountCreate(param).Create(data);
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
        public ApiResultObject<HIS_SERE_SERV_DISCOUNT> Update(HIS_SERE_SERV_DISCOUNT data)
        {
            ApiResultObject<HIS_SERE_SERV_DISCOUNT> result = new ApiResultObject<HIS_SERE_SERV_DISCOUNT>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_SERE_SERV_DISCOUNT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisSereServDiscountUpdate(param).Update(data);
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
        public ApiResultObject<HIS_SERE_SERV_DISCOUNT> ChangeLock(long id)
        {
            ApiResultObject<HIS_SERE_SERV_DISCOUNT> result = new ApiResultObject<HIS_SERE_SERV_DISCOUNT>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_SERE_SERV_DISCOUNT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisSereServDiscountLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_SERE_SERV_DISCOUNT> Lock(long id)
        {
            ApiResultObject<HIS_SERE_SERV_DISCOUNT> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_SERE_SERV_DISCOUNT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisSereServDiscountLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_SERE_SERV_DISCOUNT> Unlock(long id)
        {
            ApiResultObject<HIS_SERE_SERV_DISCOUNT> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_SERE_SERV_DISCOUNT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisSereServDiscountLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisSereServDiscountTruncate(param).Truncate(id);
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
