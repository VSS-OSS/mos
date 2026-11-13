using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisMimsMapping
{
    public partial class HisMimsMappingManager : BusinessBase
    {
        public HisMimsMappingManager()
            : base()
        {

        }
        
        public HisMimsMappingManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_MIMS_MAPPING>> Get(HisMimsMappingFilterQuery filter)
        {
            ApiResultObject<List<HIS_MIMS_MAPPING>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_MIMS_MAPPING> resultData = null;
                if (valid)
                {
                    resultData = new HisMimsMappingGet(param).Get(filter);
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
        public ApiResultObject<HIS_MIMS_MAPPING> Create(HIS_MIMS_MAPPING data)
        {
            ApiResultObject<HIS_MIMS_MAPPING> result = new ApiResultObject<HIS_MIMS_MAPPING>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_MIMS_MAPPING resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisMimsMappingCreate(param).Create(data);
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
        public ApiResultObject<HIS_MIMS_MAPPING> Update(HIS_MIMS_MAPPING data)
        {
            ApiResultObject<HIS_MIMS_MAPPING> result = new ApiResultObject<HIS_MIMS_MAPPING>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_MIMS_MAPPING resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisMimsMappingUpdate(param).Update(data);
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
        public ApiResultObject<HIS_MIMS_MAPPING> ChangeLock(long id)
        {
            ApiResultObject<HIS_MIMS_MAPPING> result = new ApiResultObject<HIS_MIMS_MAPPING>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_MIMS_MAPPING resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisMimsMappingLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_MIMS_MAPPING> Lock(long id)
        {
            ApiResultObject<HIS_MIMS_MAPPING> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_MIMS_MAPPING resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisMimsMappingLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_MIMS_MAPPING> Unlock(long id)
        {
            ApiResultObject<HIS_MIMS_MAPPING> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_MIMS_MAPPING resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisMimsMappingLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisMimsMappingTruncate(param).Truncate(id);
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
