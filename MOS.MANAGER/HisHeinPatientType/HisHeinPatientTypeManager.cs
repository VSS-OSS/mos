using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisHeinPatientType
{
    public partial class HisHeinPatientTypeManager : BusinessBase
    {
        public HisHeinPatientTypeManager()
            : base()
        {

        }
        
        public HisHeinPatientTypeManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_HEIN_PATIENT_TYPE>> Get(HisHeinPatientTypeFilterQuery filter)
        {
            ApiResultObject<List<HIS_HEIN_PATIENT_TYPE>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_HEIN_PATIENT_TYPE> resultData = null;
                if (valid)
                {
                    resultData = new HisHeinPatientTypeGet(param).Get(filter);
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
        public ApiResultObject<HIS_HEIN_PATIENT_TYPE> Create(HIS_HEIN_PATIENT_TYPE data)
        {
            ApiResultObject<HIS_HEIN_PATIENT_TYPE> result = new ApiResultObject<HIS_HEIN_PATIENT_TYPE>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_HEIN_PATIENT_TYPE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisHeinPatientTypeCreate(param).Create(data);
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
        public ApiResultObject<HIS_HEIN_PATIENT_TYPE> Update(HIS_HEIN_PATIENT_TYPE data)
        {
            ApiResultObject<HIS_HEIN_PATIENT_TYPE> result = new ApiResultObject<HIS_HEIN_PATIENT_TYPE>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_HEIN_PATIENT_TYPE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisHeinPatientTypeUpdate(param).Update(data);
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
        public ApiResultObject<HIS_HEIN_PATIENT_TYPE> ChangeLock(long id)
        {
            ApiResultObject<HIS_HEIN_PATIENT_TYPE> result = new ApiResultObject<HIS_HEIN_PATIENT_TYPE>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_HEIN_PATIENT_TYPE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisHeinPatientTypeLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_HEIN_PATIENT_TYPE> Lock(long id)
        {
            ApiResultObject<HIS_HEIN_PATIENT_TYPE> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_HEIN_PATIENT_TYPE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisHeinPatientTypeLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_HEIN_PATIENT_TYPE> Unlock(long id)
        {
            ApiResultObject<HIS_HEIN_PATIENT_TYPE> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_HEIN_PATIENT_TYPE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisHeinPatientTypeLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisHeinPatientTypeTruncate(param).Truncate(id);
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
