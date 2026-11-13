using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisConsultationReg
{
    public partial class HisConsultationRegManager : BusinessBase
    {
        public HisConsultationRegManager()
            : base()
        {

        }
        
        public HisConsultationRegManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_CONSULTATION_REG>> Get(HisConsultationRegFilterQuery filter)
        {
            ApiResultObject<List<HIS_CONSULTATION_REG>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_CONSULTATION_REG> resultData = null;
                if (valid)
                {
                    resultData = new HisConsultationRegGet(param).Get(filter);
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
        public ApiResultObject<HIS_CONSULTATION_REG> Create(HIS_CONSULTATION_REG data)
        {
            ApiResultObject<HIS_CONSULTATION_REG> result = new ApiResultObject<HIS_CONSULTATION_REG>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_CONSULTATION_REG resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisConsultationRegCreate(param).Create(data);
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
        public ApiResultObject<HIS_CONSULTATION_REG> Update(HIS_CONSULTATION_REG data)
        {
            ApiResultObject<HIS_CONSULTATION_REG> result = new ApiResultObject<HIS_CONSULTATION_REG>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_CONSULTATION_REG resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisConsultationRegUpdate(param).Update(data);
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
        public ApiResultObject<HIS_CONSULTATION_REG> ChangeLock(long id)
        {
            ApiResultObject<HIS_CONSULTATION_REG> result = new ApiResultObject<HIS_CONSULTATION_REG>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_CONSULTATION_REG resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisConsultationRegLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_CONSULTATION_REG> Lock(long id)
        {
            ApiResultObject<HIS_CONSULTATION_REG> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_CONSULTATION_REG resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisConsultationRegLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_CONSULTATION_REG> Unlock(long id)
        {
            ApiResultObject<HIS_CONSULTATION_REG> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_CONSULTATION_REG resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisConsultationRegLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisConsultationRegTruncate(param).Truncate(id);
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
