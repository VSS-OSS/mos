using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisBltyPreparations
{
    public partial class HisBltyPreparationsManager : BusinessBase
    {
        public HisBltyPreparationsManager()
            : base()
        {

        }
        
        public HisBltyPreparationsManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_BLTY_PREPARATIONS>> Get(HisBltyPreparationsFilterQuery filter)
        {
            ApiResultObject<List<HIS_BLTY_PREPARATIONS>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_BLTY_PREPARATIONS> resultData = null;
                if (valid)
                {
                    resultData = new HisBltyPreparationsGet(param).Get(filter);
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
        public ApiResultObject<HIS_BLTY_PREPARATIONS> Create(HIS_BLTY_PREPARATIONS data)
        {
            ApiResultObject<HIS_BLTY_PREPARATIONS> result = new ApiResultObject<HIS_BLTY_PREPARATIONS>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_BLTY_PREPARATIONS resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisBltyPreparationsCreate(param).Create(data);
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
        public ApiResultObject<HIS_BLTY_PREPARATIONS> Update(HIS_BLTY_PREPARATIONS data)
        {
            ApiResultObject<HIS_BLTY_PREPARATIONS> result = new ApiResultObject<HIS_BLTY_PREPARATIONS>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_BLTY_PREPARATIONS resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisBltyPreparationsUpdate(param).Update(data);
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
        public ApiResultObject<HIS_BLTY_PREPARATIONS> ChangeLock(long id)
        {
            ApiResultObject<HIS_BLTY_PREPARATIONS> result = new ApiResultObject<HIS_BLTY_PREPARATIONS>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_BLTY_PREPARATIONS resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisBltyPreparationsLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_BLTY_PREPARATIONS> Lock(long id)
        {
            ApiResultObject<HIS_BLTY_PREPARATIONS> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_BLTY_PREPARATIONS resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisBltyPreparationsLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_BLTY_PREPARATIONS> Unlock(long id)
        {
            ApiResultObject<HIS_BLTY_PREPARATIONS> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_BLTY_PREPARATIONS resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisBltyPreparationsLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisBltyPreparationsTruncate(param).Truncate(id);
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
