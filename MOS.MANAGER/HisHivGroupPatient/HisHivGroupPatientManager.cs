using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisHivGroupPatient
{
    public partial class HisHivGroupPatientManager : BusinessBase
    {
        public HisHivGroupPatientManager()
            : base()
        {

        }
        
        public HisHivGroupPatientManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_HIV_GROUP_PATIENT>> Get(HisHivGroupPatientFilterQuery filter)
        {
            ApiResultObject<List<HIS_HIV_GROUP_PATIENT>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_HIV_GROUP_PATIENT> resultData = null;
                if (valid)
                {
                    resultData = new HisHivGroupPatientGet(param).Get(filter);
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
        public ApiResultObject<HIS_HIV_GROUP_PATIENT> Create(HIS_HIV_GROUP_PATIENT data)
        {
            ApiResultObject<HIS_HIV_GROUP_PATIENT> result = new ApiResultObject<HIS_HIV_GROUP_PATIENT>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_HIV_GROUP_PATIENT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisHivGroupPatientCreate(param).Create(data);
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
        public ApiResultObject<HIS_HIV_GROUP_PATIENT> Update(HIS_HIV_GROUP_PATIENT data)
        {
            ApiResultObject<HIS_HIV_GROUP_PATIENT> result = new ApiResultObject<HIS_HIV_GROUP_PATIENT>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_HIV_GROUP_PATIENT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisHivGroupPatientUpdate(param).Update(data);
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
        public ApiResultObject<HIS_HIV_GROUP_PATIENT> ChangeLock(long id)
        {
            ApiResultObject<HIS_HIV_GROUP_PATIENT> result = new ApiResultObject<HIS_HIV_GROUP_PATIENT>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_HIV_GROUP_PATIENT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisHivGroupPatientLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_HIV_GROUP_PATIENT> Lock(long id)
        {
            ApiResultObject<HIS_HIV_GROUP_PATIENT> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_HIV_GROUP_PATIENT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisHivGroupPatientLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_HIV_GROUP_PATIENT> Unlock(long id)
        {
            ApiResultObject<HIS_HIV_GROUP_PATIENT> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_HIV_GROUP_PATIENT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisHivGroupPatientLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisHivGroupPatientTruncate(param).Truncate(id);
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
