using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisMimsAllergyMapping
{
    public partial class HisMimsAllergyMappingManager : BusinessBase
    {
        public HisMimsAllergyMappingManager()
            : base()
        {

        }
        
        public HisMimsAllergyMappingManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_MIMS_ALLERGY_MAPPING>> Get(HisMimsAllergyMappingFilterQuery filter)
        {
            ApiResultObject<List<HIS_MIMS_ALLERGY_MAPPING>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_MIMS_ALLERGY_MAPPING> resultData = null;
                if (valid)
                {
                    resultData = new HisMimsAllergyMappingGet(param).Get(filter);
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
        public ApiResultObject<HIS_MIMS_ALLERGY_MAPPING> Create(HIS_MIMS_ALLERGY_MAPPING data)
        {
            ApiResultObject<HIS_MIMS_ALLERGY_MAPPING> result = new ApiResultObject<HIS_MIMS_ALLERGY_MAPPING>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_MIMS_ALLERGY_MAPPING resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisMimsAllergyMappingCreate(param).Create(data);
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
        public ApiResultObject<HIS_MIMS_ALLERGY_MAPPING> Update(HIS_MIMS_ALLERGY_MAPPING data)
        {
            ApiResultObject<HIS_MIMS_ALLERGY_MAPPING> result = new ApiResultObject<HIS_MIMS_ALLERGY_MAPPING>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_MIMS_ALLERGY_MAPPING resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisMimsAllergyMappingUpdate(param).Update(data);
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
        public ApiResultObject<HIS_MIMS_ALLERGY_MAPPING> ChangeLock(long id)
        {
            ApiResultObject<HIS_MIMS_ALLERGY_MAPPING> result = new ApiResultObject<HIS_MIMS_ALLERGY_MAPPING>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_MIMS_ALLERGY_MAPPING resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisMimsAllergyMappingLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_MIMS_ALLERGY_MAPPING> Lock(long id)
        {
            ApiResultObject<HIS_MIMS_ALLERGY_MAPPING> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_MIMS_ALLERGY_MAPPING resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisMimsAllergyMappingLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_MIMS_ALLERGY_MAPPING> Unlock(long id)
        {
            ApiResultObject<HIS_MIMS_ALLERGY_MAPPING> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_MIMS_ALLERGY_MAPPING resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisMimsAllergyMappingLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisMimsAllergyMappingTruncate(param).Truncate(id);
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
