using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSereNmse
{
    public partial class HisSereNmseManager : BusinessBase
    {
        public HisSereNmseManager()
            : base()
        {

        }
        
        public HisSereNmseManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_SERE_NMSE>> Get(HisSereNmseFilterQuery filter)
        {
            ApiResultObject<List<HIS_SERE_NMSE>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_SERE_NMSE> resultData = null;
                if (valid)
                {
                    resultData = new HisSereNmseGet(param).Get(filter);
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
        public ApiResultObject<HIS_SERE_NMSE> Create(HIS_SERE_NMSE data)
        {
            ApiResultObject<HIS_SERE_NMSE> result = new ApiResultObject<HIS_SERE_NMSE>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_SERE_NMSE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisSereNmseCreate(param).Create(data);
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
        public ApiResultObject<HIS_SERE_NMSE> Update(HIS_SERE_NMSE data)
        {
            ApiResultObject<HIS_SERE_NMSE> result = new ApiResultObject<HIS_SERE_NMSE>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_SERE_NMSE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisSereNmseUpdate(param).Update(data);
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
        public ApiResultObject<HIS_SERE_NMSE> ChangeLock(long id)
        {
            ApiResultObject<HIS_SERE_NMSE> result = new ApiResultObject<HIS_SERE_NMSE>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_SERE_NMSE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisSereNmseLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_SERE_NMSE> Lock(long id)
        {
            ApiResultObject<HIS_SERE_NMSE> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_SERE_NMSE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisSereNmseLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_SERE_NMSE> Unlock(long id)
        {
            ApiResultObject<HIS_SERE_NMSE> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_SERE_NMSE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisSereNmseLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisSereNmseTruncate(param).Truncate(id);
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
