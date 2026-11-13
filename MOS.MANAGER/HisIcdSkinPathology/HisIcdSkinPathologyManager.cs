using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisIcdSkinPathology
{
    public partial class HisIcdSkinPathologyManager : BusinessBase
    {
        public HisIcdSkinPathologyManager()
            : base()
        {

        }
        
        public HisIcdSkinPathologyManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_ICD_SKIN_PATHOLOGY>> Get(HisIcdSkinPathologyFilterQuery filter)
        {
            ApiResultObject<List<HIS_ICD_SKIN_PATHOLOGY>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_ICD_SKIN_PATHOLOGY> resultData = null;
                if (valid)
                {
                    resultData = new HisIcdSkinPathologyGet(param).Get(filter);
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
        public ApiResultObject<HIS_ICD_SKIN_PATHOLOGY> Create(HIS_ICD_SKIN_PATHOLOGY data)
        {
            ApiResultObject<HIS_ICD_SKIN_PATHOLOGY> result = new ApiResultObject<HIS_ICD_SKIN_PATHOLOGY>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_ICD_SKIN_PATHOLOGY resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisIcdSkinPathologyCreate(param).Create(data);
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
        public ApiResultObject<HIS_ICD_SKIN_PATHOLOGY> Update(HIS_ICD_SKIN_PATHOLOGY data)
        {
            ApiResultObject<HIS_ICD_SKIN_PATHOLOGY> result = new ApiResultObject<HIS_ICD_SKIN_PATHOLOGY>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_ICD_SKIN_PATHOLOGY resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisIcdSkinPathologyUpdate(param).Update(data);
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
        public ApiResultObject<HIS_ICD_SKIN_PATHOLOGY> ChangeLock(long id)
        {
            ApiResultObject<HIS_ICD_SKIN_PATHOLOGY> result = new ApiResultObject<HIS_ICD_SKIN_PATHOLOGY>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_ICD_SKIN_PATHOLOGY resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisIcdSkinPathologyLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_ICD_SKIN_PATHOLOGY> Lock(long id)
        {
            ApiResultObject<HIS_ICD_SKIN_PATHOLOGY> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_ICD_SKIN_PATHOLOGY resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisIcdSkinPathologyLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_ICD_SKIN_PATHOLOGY> Unlock(long id)
        {
            ApiResultObject<HIS_ICD_SKIN_PATHOLOGY> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_ICD_SKIN_PATHOLOGY resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisIcdSkinPathologyLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisIcdSkinPathologyTruncate(param).Truncate(id);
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
