using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisBidMetyAdjust
{
    public partial class HisBidMetyAdjustManager : BusinessBase
    {
        public HisBidMetyAdjustManager()
            : base()
        {

        }
        
        public HisBidMetyAdjustManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_BID_METY_ADJUST>> Get(HisBidMetyAdjustFilterQuery filter)
        {
            ApiResultObject<List<HIS_BID_METY_ADJUST>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_BID_METY_ADJUST> resultData = null;
                if (valid)
                {
                    resultData = new HisBidMetyAdjustGet(param).Get(filter);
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
        public ApiResultObject<HIS_BID_METY_ADJUST> Create(HIS_BID_METY_ADJUST data)
        {
            ApiResultObject<HIS_BID_METY_ADJUST> result = new ApiResultObject<HIS_BID_METY_ADJUST>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_BID_METY_ADJUST resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisBidMetyAdjustCreate(param).Create(data);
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
        public ApiResultObject<HIS_BID_METY_ADJUST> Update(HIS_BID_METY_ADJUST data)
        {
            ApiResultObject<HIS_BID_METY_ADJUST> result = new ApiResultObject<HIS_BID_METY_ADJUST>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_BID_METY_ADJUST resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisBidMetyAdjustUpdate(param).Update(data);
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
        public ApiResultObject<HIS_BID_METY_ADJUST> ChangeLock(long id)
        {
            ApiResultObject<HIS_BID_METY_ADJUST> result = new ApiResultObject<HIS_BID_METY_ADJUST>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_BID_METY_ADJUST resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisBidMetyAdjustLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_BID_METY_ADJUST> Lock(long id)
        {
            ApiResultObject<HIS_BID_METY_ADJUST> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_BID_METY_ADJUST resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisBidMetyAdjustLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_BID_METY_ADJUST> Unlock(long id)
        {
            ApiResultObject<HIS_BID_METY_ADJUST> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_BID_METY_ADJUST resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisBidMetyAdjustLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisBidMetyAdjustTruncate(param).Truncate(id);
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
