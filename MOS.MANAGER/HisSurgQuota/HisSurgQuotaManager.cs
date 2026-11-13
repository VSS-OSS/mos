using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSurgQuota
{
    public partial class HisSurgQuotaManager : BusinessBase
    {
        public HisSurgQuotaManager()
            : base()
        {

        }
        
        public HisSurgQuotaManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_SURG_QUOTA>> Get(HisSurgQuotaFilterQuery filter)
        {
            ApiResultObject<List<HIS_SURG_QUOTA>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_SURG_QUOTA> resultData = null;
                if (valid)
                {
                    resultData = new HisSurgQuotaGet(param).Get(filter);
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
        public ApiResultObject<HIS_SURG_QUOTA> Create(HIS_SURG_QUOTA data)
        {
            ApiResultObject<HIS_SURG_QUOTA> result = new ApiResultObject<HIS_SURG_QUOTA>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_SURG_QUOTA resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisSurgQuotaCreate(param).Create(data);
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
        public ApiResultObject<HIS_SURG_QUOTA> Update(HIS_SURG_QUOTA data)
        {
            ApiResultObject<HIS_SURG_QUOTA> result = new ApiResultObject<HIS_SURG_QUOTA>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_SURG_QUOTA resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisSurgQuotaUpdate(param).Update(data);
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
        public ApiResultObject<HIS_SURG_QUOTA> ChangeLock(long id)
        {
            ApiResultObject<HIS_SURG_QUOTA> result = new ApiResultObject<HIS_SURG_QUOTA>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_SURG_QUOTA resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisSurgQuotaLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_SURG_QUOTA> Lock(long id)
        {
            ApiResultObject<HIS_SURG_QUOTA> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_SURG_QUOTA resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisSurgQuotaLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_SURG_QUOTA> Unlock(long id)
        {
            ApiResultObject<HIS_SURG_QUOTA> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_SURG_QUOTA resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisSurgQuotaLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisSurgQuotaTruncate(param).Truncate(id);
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
