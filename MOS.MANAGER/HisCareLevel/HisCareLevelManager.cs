using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisCareLevel
{
    public partial class HisCareLevelManager : BusinessBase
    {
        public HisCareLevelManager()
            : base()
        {

        }
        
        public HisCareLevelManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_CARE_LEVEL>> Get(HisCareLevelFilterQuery filter)
        {
            ApiResultObject<List<HIS_CARE_LEVEL>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_CARE_LEVEL> resultData = null;
                if (valid)
                {
                    resultData = new HisCareLevelGet(param).Get(filter);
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
        public ApiResultObject<HIS_CARE_LEVEL> Create(HIS_CARE_LEVEL data)
        {
            ApiResultObject<HIS_CARE_LEVEL> result = new ApiResultObject<HIS_CARE_LEVEL>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_CARE_LEVEL resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisCareLevelCreate(param).Create(data);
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
        public ApiResultObject<HIS_CARE_LEVEL> Update(HIS_CARE_LEVEL data)
        {
            ApiResultObject<HIS_CARE_LEVEL> result = new ApiResultObject<HIS_CARE_LEVEL>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_CARE_LEVEL resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisCareLevelUpdate(param).Update(data);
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
        public ApiResultObject<HIS_CARE_LEVEL> ChangeLock(long id)
        {
            ApiResultObject<HIS_CARE_LEVEL> result = new ApiResultObject<HIS_CARE_LEVEL>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_CARE_LEVEL resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisCareLevelLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_CARE_LEVEL> Lock(long id)
        {
            ApiResultObject<HIS_CARE_LEVEL> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_CARE_LEVEL resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisCareLevelLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_CARE_LEVEL> Unlock(long id)
        {
            ApiResultObject<HIS_CARE_LEVEL> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_CARE_LEVEL resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisCareLevelLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisCareLevelTruncate(param).Truncate(id);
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
