using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisDiet
{
    public partial class HisDietManager : BusinessBase
    {
        public HisDietManager()
            : base()
        {

        }
        
        public HisDietManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_DIET>> Get(HisDietFilterQuery filter)
        {
            ApiResultObject<List<HIS_DIET>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_DIET> resultData = null;
                if (valid)
                {
                    resultData = new HisDietGet(param).Get(filter);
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
        public ApiResultObject<HIS_DIET> Create(HIS_DIET data)
        {
            ApiResultObject<HIS_DIET> result = new ApiResultObject<HIS_DIET>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_DIET resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisDietCreate(param).Create(data);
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
        public ApiResultObject<HIS_DIET> Update(HIS_DIET data)
        {
            ApiResultObject<HIS_DIET> result = new ApiResultObject<HIS_DIET>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_DIET resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisDietUpdate(param).Update(data);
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
        public ApiResultObject<HIS_DIET> ChangeLock(long id)
        {
            ApiResultObject<HIS_DIET> result = new ApiResultObject<HIS_DIET>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_DIET resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisDietLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_DIET> Lock(long id)
        {
            ApiResultObject<HIS_DIET> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_DIET resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisDietLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_DIET> Unlock(long id)
        {
            ApiResultObject<HIS_DIET> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_DIET resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisDietLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisDietDelete(param).Delete(id);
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
