using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisRegimenTuberculosis
{
    public partial class HisRegimenTuberculosisManager : BusinessBase
    {
        public HisRegimenTuberculosisManager()
            : base()
        {

        }
        
        public HisRegimenTuberculosisManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_REGIMEN_TUBERCULOSIS>> Get(HisRegimenTuberculosisFilterQuery filter)
        {
            ApiResultObject<List<HIS_REGIMEN_TUBERCULOSIS>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_REGIMEN_TUBERCULOSIS> resultData = null;
                if (valid)
                {
                    resultData = new HisRegimenTuberculosisGet(param).Get(filter);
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
        public ApiResultObject<HIS_REGIMEN_TUBERCULOSIS> Create(HIS_REGIMEN_TUBERCULOSIS data)
        {
            ApiResultObject<HIS_REGIMEN_TUBERCULOSIS> result = new ApiResultObject<HIS_REGIMEN_TUBERCULOSIS>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_REGIMEN_TUBERCULOSIS resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisRegimenTuberculosisCreate(param).Create(data);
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
        public ApiResultObject<HIS_REGIMEN_TUBERCULOSIS> Update(HIS_REGIMEN_TUBERCULOSIS data)
        {
            ApiResultObject<HIS_REGIMEN_TUBERCULOSIS> result = new ApiResultObject<HIS_REGIMEN_TUBERCULOSIS>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_REGIMEN_TUBERCULOSIS resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisRegimenTuberculosisUpdate(param).Update(data);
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
        public ApiResultObject<HIS_REGIMEN_TUBERCULOSIS> ChangeLock(long id)
        {
            ApiResultObject<HIS_REGIMEN_TUBERCULOSIS> result = new ApiResultObject<HIS_REGIMEN_TUBERCULOSIS>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_REGIMEN_TUBERCULOSIS resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisRegimenTuberculosisLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_REGIMEN_TUBERCULOSIS> Lock(long id)
        {
            ApiResultObject<HIS_REGIMEN_TUBERCULOSIS> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_REGIMEN_TUBERCULOSIS resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisRegimenTuberculosisLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_REGIMEN_TUBERCULOSIS> Unlock(long id)
        {
            ApiResultObject<HIS_REGIMEN_TUBERCULOSIS> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_REGIMEN_TUBERCULOSIS resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisRegimenTuberculosisLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisRegimenTuberculosisTruncate(param).Truncate(id);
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
