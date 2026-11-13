using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisPatientPackageDt
{
    public partial class HisPatientPackageDtManager : BusinessBase
    {
        public HisPatientPackageDtManager()
            : base()
        {

        }
        
        public HisPatientPackageDtManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_PATIENT_PACKAGE_DT>> Get(HisPatientPackageDtFilterQuery filter)
        {
            ApiResultObject<List<HIS_PATIENT_PACKAGE_DT>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_PATIENT_PACKAGE_DT> resultData = null;
                if (valid)
                {
                    resultData = new HisPatientPackageDtGet(param).Get(filter);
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
        public ApiResultObject<HIS_PATIENT_PACKAGE_DT> Create(HIS_PATIENT_PACKAGE_DT data)
        {
            ApiResultObject<HIS_PATIENT_PACKAGE_DT> result = new ApiResultObject<HIS_PATIENT_PACKAGE_DT>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_PATIENT_PACKAGE_DT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisPatientPackageDtCreate(param).Create(data);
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
        public ApiResultObject<HIS_PATIENT_PACKAGE_DT> Update(HIS_PATIENT_PACKAGE_DT data)
        {
            ApiResultObject<HIS_PATIENT_PACKAGE_DT> result = new ApiResultObject<HIS_PATIENT_PACKAGE_DT>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_PATIENT_PACKAGE_DT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisPatientPackageDtUpdate(param).Update(data);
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
        public ApiResultObject<HIS_PATIENT_PACKAGE_DT> ChangeLock(long id)
        {
            ApiResultObject<HIS_PATIENT_PACKAGE_DT> result = new ApiResultObject<HIS_PATIENT_PACKAGE_DT>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_PATIENT_PACKAGE_DT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisPatientPackageDtLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_PATIENT_PACKAGE_DT> Lock(long id)
        {
            ApiResultObject<HIS_PATIENT_PACKAGE_DT> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_PATIENT_PACKAGE_DT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisPatientPackageDtLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_PATIENT_PACKAGE_DT> Unlock(long id)
        {
            ApiResultObject<HIS_PATIENT_PACKAGE_DT> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_PATIENT_PACKAGE_DT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisPatientPackageDtLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisPatientPackageDtTruncate(param).Truncate(id);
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
