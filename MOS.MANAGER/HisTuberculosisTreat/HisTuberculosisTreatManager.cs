using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTuberculosisTreat
{
    public partial class HisTuberculosisTreatManager : BusinessBase
    {
        public HisTuberculosisTreatManager()
            : base()
        {

        }
        
        public HisTuberculosisTreatManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_TUBERCULOSIS_TREAT>> Get(HisTuberculosisTreatFilterQuery filter)
        {
            ApiResultObject<List<HIS_TUBERCULOSIS_TREAT>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_TUBERCULOSIS_TREAT> resultData = null;
                if (valid)
                {
                    resultData = new HisTuberculosisTreatGet(param).Get(filter);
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
        public ApiResultObject<HIS_TUBERCULOSIS_TREAT> Create(HIS_TUBERCULOSIS_TREAT data)
        {
            ApiResultObject<HIS_TUBERCULOSIS_TREAT> result = new ApiResultObject<HIS_TUBERCULOSIS_TREAT>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_TUBERCULOSIS_TREAT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisTuberculosisTreatCreate(param).Create(data);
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
        public ApiResultObject<HIS_TUBERCULOSIS_TREAT> Update(HIS_TUBERCULOSIS_TREAT data)
        {
            ApiResultObject<HIS_TUBERCULOSIS_TREAT> result = new ApiResultObject<HIS_TUBERCULOSIS_TREAT>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_TUBERCULOSIS_TREAT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisTuberculosisTreatUpdate(param).Update(data);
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
        public ApiResultObject<HIS_TUBERCULOSIS_TREAT> ChangeLock(long id)
        {
            ApiResultObject<HIS_TUBERCULOSIS_TREAT> result = new ApiResultObject<HIS_TUBERCULOSIS_TREAT>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_TUBERCULOSIS_TREAT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisTuberculosisTreatLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_TUBERCULOSIS_TREAT> Lock(long id)
        {
            ApiResultObject<HIS_TUBERCULOSIS_TREAT> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_TUBERCULOSIS_TREAT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisTuberculosisTreatLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_TUBERCULOSIS_TREAT> Unlock(long id)
        {
            ApiResultObject<HIS_TUBERCULOSIS_TREAT> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_TUBERCULOSIS_TREAT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisTuberculosisTreatLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisTuberculosisTreatTruncate(param).Truncate(id);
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
