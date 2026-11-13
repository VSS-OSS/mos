using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisLocationNode
{
    public partial class HisLocationNodeManager : BusinessBase
    {
        public HisLocationNodeManager()
            : base()
        {

        }
        
        public HisLocationNodeManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_LOCATION_NODE>> Get(HisLocationNodeFilterQuery filter)
        {
            ApiResultObject<List<HIS_LOCATION_NODE>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_LOCATION_NODE> resultData = null;
                if (valid)
                {
                    resultData = new HisLocationNodeGet(param).Get(filter);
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
        public ApiResultObject<HIS_LOCATION_NODE> Create(HIS_LOCATION_NODE data)
        {
            ApiResultObject<HIS_LOCATION_NODE> result = new ApiResultObject<HIS_LOCATION_NODE>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_LOCATION_NODE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisLocationNodeCreate(param).Create(data);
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
        public ApiResultObject<HIS_LOCATION_NODE> Update(HIS_LOCATION_NODE data)
        {
            ApiResultObject<HIS_LOCATION_NODE> result = new ApiResultObject<HIS_LOCATION_NODE>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_LOCATION_NODE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisLocationNodeUpdate(param).Update(data);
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
        public ApiResultObject<HIS_LOCATION_NODE> ChangeLock(long id)
        {
            ApiResultObject<HIS_LOCATION_NODE> result = new ApiResultObject<HIS_LOCATION_NODE>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_LOCATION_NODE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisLocationNodeLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_LOCATION_NODE> Lock(long id)
        {
            ApiResultObject<HIS_LOCATION_NODE> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_LOCATION_NODE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisLocationNodeLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_LOCATION_NODE> Unlock(long id)
        {
            ApiResultObject<HIS_LOCATION_NODE> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_LOCATION_NODE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisLocationNodeLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisLocationNodeTruncate(param).Truncate(id);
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
