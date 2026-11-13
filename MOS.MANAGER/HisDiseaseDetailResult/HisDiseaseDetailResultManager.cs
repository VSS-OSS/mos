using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisDiseaseDetailResult
{
    public partial class HisDiseaseDetailResultManager : BusinessBase
    {
        public HisDiseaseDetailResultManager()
            : base()
        {

        }
        
        public HisDiseaseDetailResultManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_DISEASE_DETAIL_RESULT>> Get(HisDiseaseDetailResultFilterQuery filter)
        {
            ApiResultObject<List<HIS_DISEASE_DETAIL_RESULT>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_DISEASE_DETAIL_RESULT> resultData = null;
                if (valid)
                {
                    resultData = new HisDiseaseDetailResultGet(param).Get(filter);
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
        public ApiResultObject<HIS_DISEASE_DETAIL_RESULT> Create(HIS_DISEASE_DETAIL_RESULT data)
        {
            ApiResultObject<HIS_DISEASE_DETAIL_RESULT> result = new ApiResultObject<HIS_DISEASE_DETAIL_RESULT>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_DISEASE_DETAIL_RESULT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisDiseaseDetailResultCreate(param).Create(data);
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
        public ApiResultObject<HIS_DISEASE_DETAIL_RESULT> Update(HIS_DISEASE_DETAIL_RESULT data)
        {
            ApiResultObject<HIS_DISEASE_DETAIL_RESULT> result = new ApiResultObject<HIS_DISEASE_DETAIL_RESULT>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_DISEASE_DETAIL_RESULT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisDiseaseDetailResultUpdate(param).Update(data);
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
        public ApiResultObject<HIS_DISEASE_DETAIL_RESULT> ChangeLock(long id)
        {
            ApiResultObject<HIS_DISEASE_DETAIL_RESULT> result = new ApiResultObject<HIS_DISEASE_DETAIL_RESULT>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_DISEASE_DETAIL_RESULT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisDiseaseDetailResultLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_DISEASE_DETAIL_RESULT> Lock(long id)
        {
            ApiResultObject<HIS_DISEASE_DETAIL_RESULT> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_DISEASE_DETAIL_RESULT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisDiseaseDetailResultLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_DISEASE_DETAIL_RESULT> Unlock(long id)
        {
            ApiResultObject<HIS_DISEASE_DETAIL_RESULT> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_DISEASE_DETAIL_RESULT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisDiseaseDetailResultLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisDiseaseDetailResultTruncate(param).Truncate(id);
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
