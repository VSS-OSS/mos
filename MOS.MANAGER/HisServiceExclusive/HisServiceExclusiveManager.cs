using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisServiceExclusive
{
    public partial class HisServiceExclusiveManager : BusinessBase
    {
        public HisServiceExclusiveManager()
            : base()
        {

        }
        
        public HisServiceExclusiveManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_SERVICE_EXCLUSIVE>> Get(HisServiceExclusiveFilterQuery filter)
        {
            ApiResultObject<List<HIS_SERVICE_EXCLUSIVE>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_SERVICE_EXCLUSIVE> resultData = null;
                if (valid)
                {
                    resultData = new HisServiceExclusiveGet(param).Get(filter);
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
        public ApiResultObject<HIS_SERVICE_EXCLUSIVE> Create(HIS_SERVICE_EXCLUSIVE data)
        {
            ApiResultObject<HIS_SERVICE_EXCLUSIVE> result = new ApiResultObject<HIS_SERVICE_EXCLUSIVE>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_SERVICE_EXCLUSIVE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisServiceExclusiveCreate(param).Create(data);
                    resultData = isSuccess ? data : null;
                    if (isSuccess) Config.HisServiceExclusiveCFG.Reload();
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
        public ApiResultObject<List<HIS_SERVICE_EXCLUSIVE>> CreateList(List<HIS_SERVICE_EXCLUSIVE> data)
        {
            ApiResultObject<List<HIS_SERVICE_EXCLUSIVE>> result = new ApiResultObject<List<HIS_SERVICE_EXCLUSIVE>>(null);

            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                List<HIS_SERVICE_EXCLUSIVE> resultData = null;
                if (valid && new HisServiceExclusiveCreate(param).CreateList(data))
                {
                    resultData = data;
                    Config.HisServiceExclusiveCFG.Reload();
                }
                result = this.PackSingleResult(resultData);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
            }

            return result;
        }

		[Logger]
        public ApiResultObject<HIS_SERVICE_EXCLUSIVE> Update(HIS_SERVICE_EXCLUSIVE data)
        {
            ApiResultObject<HIS_SERVICE_EXCLUSIVE> result = new ApiResultObject<HIS_SERVICE_EXCLUSIVE>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_SERVICE_EXCLUSIVE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisServiceExclusiveUpdate(param).Update(data);
                    resultData = isSuccess ? data : null;
                    if (isSuccess) Config.HisServiceExclusiveCFG.Reload();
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
        public ApiResultObject<List<HIS_SERVICE_EXCLUSIVE>> UpdateList(List<HIS_SERVICE_EXCLUSIVE> listData)
        {
            ApiResultObject<List<HIS_SERVICE_EXCLUSIVE>> result = new ApiResultObject<List<HIS_SERVICE_EXCLUSIVE>>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNullOrEmpty(listData);
                List<HIS_SERVICE_EXCLUSIVE> resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisServiceExclusiveUpdate(param).UpdateList(listData);
                    resultData = isSuccess ? listData : null;
                    if (isSuccess) Config.HisServiceExclusiveCFG.Reload();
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
        public ApiResultObject<HIS_SERVICE_EXCLUSIVE> ChangeLock(long id)
        {
            ApiResultObject<HIS_SERVICE_EXCLUSIVE> result = new ApiResultObject<HIS_SERVICE_EXCLUSIVE>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_SERVICE_EXCLUSIVE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisServiceExclusiveLock(param).ChangeLock(id, ref resultData);
                    if (isSuccess) Config.HisServiceExclusiveCFG.Reload();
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
        public ApiResultObject<HIS_SERVICE_EXCLUSIVE> Lock(long id)
        {
            ApiResultObject<HIS_SERVICE_EXCLUSIVE> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_SERVICE_EXCLUSIVE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisServiceExclusiveLock(param).Lock(id, ref resultData);
                    if (isSuccess) Config.HisServiceExclusiveCFG.Reload();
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
        public ApiResultObject<HIS_SERVICE_EXCLUSIVE> Unlock(long id)
        {
            ApiResultObject<HIS_SERVICE_EXCLUSIVE> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_SERVICE_EXCLUSIVE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisServiceExclusiveLock(param).Unlock(id, ref resultData);
                    if (isSuccess) Config.HisServiceExclusiveCFG.Reload();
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
                    resultData = new HisServiceExclusiveTruncate(param).Truncate(id);
                    if (resultData) Config.HisServiceExclusiveCFG.Reload();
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
        public ApiResultObject<bool> DeleteList(List<long> ids)
        {
            ApiResultObject<bool> result = new ApiResultObject<bool>(false);

            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                bool resultData = false;
                if (valid)
                {
                    resultData = new HisServiceExclusiveTruncate(param).TruncateList(ids);
                    if (resultData) Config.HisServiceExclusiveCFG.Reload();
                }
                result = this.PackSingleResult(resultData);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
            }

            return result;
        }
    }
}
