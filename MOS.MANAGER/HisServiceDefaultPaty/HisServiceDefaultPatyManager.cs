using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisServiceDefaultPaty
{
    public partial class HisServiceDefaultPatyManager : BusinessBase
    {
        public HisServiceDefaultPatyManager()
            : base()
        {

        }
        
        public HisServiceDefaultPatyManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_SERVICE_DEFAULT_PATY>> Get(HisServiceDefaultPatyFilterQuery filter)
        {
            ApiResultObject<List<HIS_SERVICE_DEFAULT_PATY>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_SERVICE_DEFAULT_PATY> resultData = null;
                if (valid)
                {
                    resultData = new HisServiceDefaultPatyGet(param).Get(filter);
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
        public ApiResultObject<HIS_SERVICE_DEFAULT_PATY> Create(HIS_SERVICE_DEFAULT_PATY data)
        {
            ApiResultObject<HIS_SERVICE_DEFAULT_PATY> result = new ApiResultObject<HIS_SERVICE_DEFAULT_PATY>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_SERVICE_DEFAULT_PATY resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisServiceDefaultPatyCreate(param).Create(data);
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
        public ApiResultObject<HIS_SERVICE_DEFAULT_PATY> Update(HIS_SERVICE_DEFAULT_PATY data)
        {
            ApiResultObject<HIS_SERVICE_DEFAULT_PATY> result = new ApiResultObject<HIS_SERVICE_DEFAULT_PATY>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_SERVICE_DEFAULT_PATY resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisServiceDefaultPatyUpdate(param).Update(data);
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
        public ApiResultObject<HIS_SERVICE_DEFAULT_PATY> ChangeLock(long id)
        {
            ApiResultObject<HIS_SERVICE_DEFAULT_PATY> result = new ApiResultObject<HIS_SERVICE_DEFAULT_PATY>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_SERVICE_DEFAULT_PATY resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisServiceDefaultPatyLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_SERVICE_DEFAULT_PATY> Lock(long id)
        {
            ApiResultObject<HIS_SERVICE_DEFAULT_PATY> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_SERVICE_DEFAULT_PATY resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisServiceDefaultPatyLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_SERVICE_DEFAULT_PATY> Unlock(long id)
        {
            ApiResultObject<HIS_SERVICE_DEFAULT_PATY> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_SERVICE_DEFAULT_PATY resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisServiceDefaultPatyLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisServiceDefaultPatyTruncate(param).Truncate(id);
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
