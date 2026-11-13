using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisMimsInteractionLog
{
    public partial class HisMimsInteractionLogManager : BusinessBase
    {
        public HisMimsInteractionLogManager()
            : base()
        {

        }
        
        public HisMimsInteractionLogManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_MIMS_INTERACTION_LOG>> Get(HisMimsInteractionLogFilterQuery filter)
        {
            ApiResultObject<List<HIS_MIMS_INTERACTION_LOG>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_MIMS_INTERACTION_LOG> resultData = null;
                if (valid)
                {
                    resultData = new HisMimsInteractionLogGet(param).Get(filter);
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
        public ApiResultObject<HIS_MIMS_INTERACTION_LOG> Create(HIS_MIMS_INTERACTION_LOG data)
        {
            ApiResultObject<HIS_MIMS_INTERACTION_LOG> result = new ApiResultObject<HIS_MIMS_INTERACTION_LOG>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_MIMS_INTERACTION_LOG resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisMimsInteractionLogCreate(param).Create(data);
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
        public ApiResultObject<HIS_MIMS_INTERACTION_LOG> Update(HIS_MIMS_INTERACTION_LOG data)
        {
            ApiResultObject<HIS_MIMS_INTERACTION_LOG> result = new ApiResultObject<HIS_MIMS_INTERACTION_LOG>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_MIMS_INTERACTION_LOG resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisMimsInteractionLogUpdate(param).Update(data);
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
        public ApiResultObject<HIS_MIMS_INTERACTION_LOG> ChangeLock(long id)
        {
            ApiResultObject<HIS_MIMS_INTERACTION_LOG> result = new ApiResultObject<HIS_MIMS_INTERACTION_LOG>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_MIMS_INTERACTION_LOG resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisMimsInteractionLogLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_MIMS_INTERACTION_LOG> Lock(long id)
        {
            ApiResultObject<HIS_MIMS_INTERACTION_LOG> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_MIMS_INTERACTION_LOG resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisMimsInteractionLogLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_MIMS_INTERACTION_LOG> Unlock(long id)
        {
            ApiResultObject<HIS_MIMS_INTERACTION_LOG> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_MIMS_INTERACTION_LOG resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisMimsInteractionLogLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisMimsInteractionLogTruncate(param).Truncate(id);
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
