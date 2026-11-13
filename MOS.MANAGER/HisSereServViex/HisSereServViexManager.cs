using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSereServViex
{
    public partial class HisSereServViexManager : BusinessBase
    {
        public HisSereServViexManager()
            : base()
        {

        }
        
        public HisSereServViexManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_SERE_SERV_VIEX>> Get(HisSereServViexFilterQuery filter)
        {
            ApiResultObject<List<HIS_SERE_SERV_VIEX>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_SERE_SERV_VIEX> resultData = null;
                if (valid)
                {
                    resultData = new HisSereServViexGet(param).Get(filter);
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
        public ApiResultObject<HIS_SERE_SERV_VIEX> Create(HIS_SERE_SERV_VIEX data)
        {
            ApiResultObject<HIS_SERE_SERV_VIEX> result = new ApiResultObject<HIS_SERE_SERV_VIEX>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_SERE_SERV_VIEX resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisSereServViexCreate(param).Create(data);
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
        public ApiResultObject<HIS_SERE_SERV_VIEX> Update(HIS_SERE_SERV_VIEX data)
        {
            ApiResultObject<HIS_SERE_SERV_VIEX> result = new ApiResultObject<HIS_SERE_SERV_VIEX>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_SERE_SERV_VIEX resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisSereServViexUpdate(param).Update(data);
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
        public ApiResultObject<HIS_SERE_SERV_VIEX> ChangeLock(long id)
        {
            ApiResultObject<HIS_SERE_SERV_VIEX> result = new ApiResultObject<HIS_SERE_SERV_VIEX>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_SERE_SERV_VIEX resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisSereServViexLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_SERE_SERV_VIEX> Lock(long id)
        {
            ApiResultObject<HIS_SERE_SERV_VIEX> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_SERE_SERV_VIEX resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisSereServViexLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_SERE_SERV_VIEX> Unlock(long id)
        {
            ApiResultObject<HIS_SERE_SERV_VIEX> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_SERE_SERV_VIEX resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisSereServViexLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisSereServViexTruncate(param).Truncate(id);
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
