using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisDrugUseAnalysis
{
    public partial class HisDrugUseAnalysisManager : BusinessBase
    {
        public HisDrugUseAnalysisManager()
            : base()
        {

        }
        
        public HisDrugUseAnalysisManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_DRUG_USE_ANALYSIS>> Get(HisDrugUseAnalysisFilterQuery filter)
        {
            ApiResultObject<List<HIS_DRUG_USE_ANALYSIS>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_DRUG_USE_ANALYSIS> resultData = null;
                if (valid)
                {
                    resultData = new HisDrugUseAnalysisGet(param).Get(filter);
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
        public ApiResultObject<HIS_DRUG_USE_ANALYSIS> Create(HIS_DRUG_USE_ANALYSIS data)
        {
            ApiResultObject<HIS_DRUG_USE_ANALYSIS> result = new ApiResultObject<HIS_DRUG_USE_ANALYSIS>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_DRUG_USE_ANALYSIS resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisDrugUseAnalysisCreate(param).Create(data);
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
        public ApiResultObject<HIS_DRUG_USE_ANALYSIS> Update(HIS_DRUG_USE_ANALYSIS data)
        {
            ApiResultObject<HIS_DRUG_USE_ANALYSIS> result = new ApiResultObject<HIS_DRUG_USE_ANALYSIS>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_DRUG_USE_ANALYSIS resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisDrugUseAnalysisUpdate(param).Update(data);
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
        public ApiResultObject<HIS_DRUG_USE_ANALYSIS> ChangeLock(long id)
        {
            ApiResultObject<HIS_DRUG_USE_ANALYSIS> result = new ApiResultObject<HIS_DRUG_USE_ANALYSIS>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_DRUG_USE_ANALYSIS resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisDrugUseAnalysisLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_DRUG_USE_ANALYSIS> Lock(long id)
        {
            ApiResultObject<HIS_DRUG_USE_ANALYSIS> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_DRUG_USE_ANALYSIS resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisDrugUseAnalysisLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_DRUG_USE_ANALYSIS> Unlock(long id)
        {
            ApiResultObject<HIS_DRUG_USE_ANALYSIS> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_DRUG_USE_ANALYSIS resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisDrugUseAnalysisLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisDrugUseAnalysisTruncate(param).Truncate(id);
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
