using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisBidMatyAdjust
{
    public partial class HisBidMatyAdjustManager : BusinessBase
    {
        public HisBidMatyAdjustManager()
            : base()
        {

        }
        
        public HisBidMatyAdjustManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_BID_MATY_ADJUST>> Get(HisBidMatyAdjustFilterQuery filter)
        {
            ApiResultObject<List<HIS_BID_MATY_ADJUST>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_BID_MATY_ADJUST> resultData = null;
                if (valid)
                {
                    resultData = new HisBidMatyAdjustGet(param).Get(filter);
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
        public ApiResultObject<HIS_BID_MATY_ADJUST> Create(HIS_BID_MATY_ADJUST data)
        {
            ApiResultObject<HIS_BID_MATY_ADJUST> result = new ApiResultObject<HIS_BID_MATY_ADJUST>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_BID_MATY_ADJUST resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisBidMatyAdjustCreate(param).Create(data);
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
        public ApiResultObject<HIS_BID_MATY_ADJUST> Update(HIS_BID_MATY_ADJUST data)
        {
            ApiResultObject<HIS_BID_MATY_ADJUST> result = new ApiResultObject<HIS_BID_MATY_ADJUST>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_BID_MATY_ADJUST resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisBidMatyAdjustUpdate(param).Update(data);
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
        public ApiResultObject<HIS_BID_MATY_ADJUST> ChangeLock(long id)
        {
            ApiResultObject<HIS_BID_MATY_ADJUST> result = new ApiResultObject<HIS_BID_MATY_ADJUST>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_BID_MATY_ADJUST resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisBidMatyAdjustLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_BID_MATY_ADJUST> Lock(long id)
        {
            ApiResultObject<HIS_BID_MATY_ADJUST> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_BID_MATY_ADJUST resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisBidMatyAdjustLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_BID_MATY_ADJUST> Unlock(long id)
        {
            ApiResultObject<HIS_BID_MATY_ADJUST> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_BID_MATY_ADJUST resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisBidMatyAdjustLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisBidMatyAdjustTruncate(param).Truncate(id);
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
