using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisConsultResultType
{
    public partial class HisConsultResultTypeManager : BusinessBase
    {
        public HisConsultResultTypeManager()
            : base()
        {

        }
        
        public HisConsultResultTypeManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_CONSULT_RESULT_TYPE>> Get(HisConsultResultTypeFilterQuery filter)
        {
            ApiResultObject<List<HIS_CONSULT_RESULT_TYPE>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_CONSULT_RESULT_TYPE> resultData = null;
                if (valid)
                {
                    resultData = new HisConsultResultTypeGet(param).Get(filter);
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
        public ApiResultObject<HIS_CONSULT_RESULT_TYPE> Create(HIS_CONSULT_RESULT_TYPE data)
        {
            ApiResultObject<HIS_CONSULT_RESULT_TYPE> result = new ApiResultObject<HIS_CONSULT_RESULT_TYPE>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_CONSULT_RESULT_TYPE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisConsultResultTypeCreate(param).Create(data);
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
        public ApiResultObject<HIS_CONSULT_RESULT_TYPE> Update(HIS_CONSULT_RESULT_TYPE data)
        {
            ApiResultObject<HIS_CONSULT_RESULT_TYPE> result = new ApiResultObject<HIS_CONSULT_RESULT_TYPE>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_CONSULT_RESULT_TYPE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisConsultResultTypeUpdate(param).Update(data);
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
        public ApiResultObject<HIS_CONSULT_RESULT_TYPE> ChangeLock(long id)
        {
            ApiResultObject<HIS_CONSULT_RESULT_TYPE> result = new ApiResultObject<HIS_CONSULT_RESULT_TYPE>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_CONSULT_RESULT_TYPE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisConsultResultTypeLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_CONSULT_RESULT_TYPE> Lock(long id)
        {
            ApiResultObject<HIS_CONSULT_RESULT_TYPE> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_CONSULT_RESULT_TYPE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisConsultResultTypeLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_CONSULT_RESULT_TYPE> Unlock(long id)
        {
            ApiResultObject<HIS_CONSULT_RESULT_TYPE> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_CONSULT_RESULT_TYPE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisConsultResultTypeLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisConsultResultTypeTruncate(param).Truncate(id);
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
