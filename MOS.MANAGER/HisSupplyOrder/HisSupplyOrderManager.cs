using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSupplyOrder
{
    public partial class HisSupplyOrderManager : BusinessBase
    {
        public HisSupplyOrderManager()
            : base()
        {

        }
        
        public HisSupplyOrderManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_SUPPLY_ORDER>> Get(HisSupplyOrderFilterQuery filter)
        {
            ApiResultObject<List<HIS_SUPPLY_ORDER>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_SUPPLY_ORDER> resultData = null;
                if (valid)
                {
                    resultData = new HisSupplyOrderGet(param).Get(filter);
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
        public ApiResultObject<HIS_SUPPLY_ORDER> Create(HIS_SUPPLY_ORDER data)
        {
            ApiResultObject<HIS_SUPPLY_ORDER> result = new ApiResultObject<HIS_SUPPLY_ORDER>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_SUPPLY_ORDER resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisSupplyOrderCreate(param).Create(data);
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
        public ApiResultObject<HIS_SUPPLY_ORDER> Update(HIS_SUPPLY_ORDER data)
        {
            ApiResultObject<HIS_SUPPLY_ORDER> result = new ApiResultObject<HIS_SUPPLY_ORDER>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_SUPPLY_ORDER resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisSupplyOrderUpdate(param).Update(data);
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
        public ApiResultObject<HIS_SUPPLY_ORDER> ChangeLock(long id)
        {
            ApiResultObject<HIS_SUPPLY_ORDER> result = new ApiResultObject<HIS_SUPPLY_ORDER>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_SUPPLY_ORDER resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisSupplyOrderLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_SUPPLY_ORDER> Lock(long id)
        {
            ApiResultObject<HIS_SUPPLY_ORDER> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_SUPPLY_ORDER resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisSupplyOrderLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_SUPPLY_ORDER> Unlock(long id)
        {
            ApiResultObject<HIS_SUPPLY_ORDER> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_SUPPLY_ORDER resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisSupplyOrderLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisSupplyOrderTruncate(param).Truncate(id);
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
