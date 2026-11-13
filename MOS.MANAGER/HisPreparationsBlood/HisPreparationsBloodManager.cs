using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisPreparationsBlood
{
    public partial class HisPreparationsBloodManager : BusinessBase
    {
        public HisPreparationsBloodManager()
            : base()
        {

        }
        
        public HisPreparationsBloodManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_PREPARATIONS_BLOOD>> Get(HisPreparationsBloodFilterQuery filter)
        {
            ApiResultObject<List<HIS_PREPARATIONS_BLOOD>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_PREPARATIONS_BLOOD> resultData = null;
                if (valid)
                {
                    resultData = new HisPreparationsBloodGet(param).Get(filter);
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
        public ApiResultObject<HIS_PREPARATIONS_BLOOD> Create(HIS_PREPARATIONS_BLOOD data)
        {
            ApiResultObject<HIS_PREPARATIONS_BLOOD> result = new ApiResultObject<HIS_PREPARATIONS_BLOOD>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_PREPARATIONS_BLOOD resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisPreparationsBloodCreate(param).Create(data);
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
        public ApiResultObject<HIS_PREPARATIONS_BLOOD> Update(HIS_PREPARATIONS_BLOOD data)
        {
            ApiResultObject<HIS_PREPARATIONS_BLOOD> result = new ApiResultObject<HIS_PREPARATIONS_BLOOD>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_PREPARATIONS_BLOOD resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisPreparationsBloodUpdate(param).Update(data);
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
        public ApiResultObject<HIS_PREPARATIONS_BLOOD> ChangeLock(long id)
        {
            ApiResultObject<HIS_PREPARATIONS_BLOOD> result = new ApiResultObject<HIS_PREPARATIONS_BLOOD>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_PREPARATIONS_BLOOD resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisPreparationsBloodLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_PREPARATIONS_BLOOD> Lock(long id)
        {
            ApiResultObject<HIS_PREPARATIONS_BLOOD> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_PREPARATIONS_BLOOD resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisPreparationsBloodLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_PREPARATIONS_BLOOD> Unlock(long id)
        {
            ApiResultObject<HIS_PREPARATIONS_BLOOD> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_PREPARATIONS_BLOOD resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisPreparationsBloodLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisPreparationsBloodTruncate(param).Truncate(id);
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
