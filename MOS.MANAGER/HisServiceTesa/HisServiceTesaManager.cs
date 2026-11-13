using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisServiceTesa
{
    public partial class HisServiceTesaManager : BusinessBase
    {
        public HisServiceTesaManager()
            : base()
        {

        }
        
        public HisServiceTesaManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_SERVICE_TESA>> Get(HisServiceTesaFilterQuery filter)
        {
            ApiResultObject<List<HIS_SERVICE_TESA>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_SERVICE_TESA> resultData = null;
                if (valid)
                {
                    resultData = new HisServiceTesaGet(param).Get(filter);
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
        public ApiResultObject<HIS_SERVICE_TESA> Create(HIS_SERVICE_TESA data)
        {
            ApiResultObject<HIS_SERVICE_TESA> result = new ApiResultObject<HIS_SERVICE_TESA>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_SERVICE_TESA resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisServiceTesaCreate(param).Create(data);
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
        public ApiResultObject<List<HIS_SERVICE_TESA>> CreateList(List<HIS_SERVICE_TESA> data)
        {
            ApiResultObject<List<HIS_SERVICE_TESA>> result = new ApiResultObject<List<HIS_SERVICE_TESA>>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                List<HIS_SERVICE_TESA> resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisServiceTesaCreate(param).CreateList(data);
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
        public ApiResultObject<HIS_SERVICE_TESA> Update(HIS_SERVICE_TESA data)
        {
            ApiResultObject<HIS_SERVICE_TESA> result = new ApiResultObject<HIS_SERVICE_TESA>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_SERVICE_TESA resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisServiceTesaUpdate(param).Update(data);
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
        public ApiResultObject<HIS_SERVICE_TESA> ChangeLock(long id)
        {
            ApiResultObject<HIS_SERVICE_TESA> result = new ApiResultObject<HIS_SERVICE_TESA>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_SERVICE_TESA resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisServiceTesaLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_SERVICE_TESA> Lock(long id)
        {
            ApiResultObject<HIS_SERVICE_TESA> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_SERVICE_TESA resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisServiceTesaLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_SERVICE_TESA> Unlock(long id)
        {
            ApiResultObject<HIS_SERVICE_TESA> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_SERVICE_TESA resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisServiceTesaLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisServiceTesaTruncate(param).Truncate(id);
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

        [Logger]
        public ApiResultObject<bool> DeleteList(List<HIS_SERVICE_TESA> listData)
        {
            ApiResultObject<bool> result = new ApiResultObject<bool>(false);

            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                bool resultData = false;
                if (valid)
                {
                    resultData = new HisServiceTesaTruncate(param).TruncateList(listData);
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
