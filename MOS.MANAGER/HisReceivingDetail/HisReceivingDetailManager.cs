using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisReceivingDetail
{
    public partial class HisReceivingDetailManager : BusinessBase
    {
        public HisReceivingDetailManager()
            : base()
        {

        }
        
        public HisReceivingDetailManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_RECEIVING_DETAIL>> Get(HisReceivingDetailFilterQuery filter)
        {
            ApiResultObject<List<HIS_RECEIVING_DETAIL>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_RECEIVING_DETAIL> resultData = null;
                if (valid)
                {
                    resultData = new HisReceivingDetailGet(param).Get(filter);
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
        public ApiResultObject<HIS_RECEIVING_DETAIL> Create(HIS_RECEIVING_DETAIL data)
        {
            ApiResultObject<HIS_RECEIVING_DETAIL> result = new ApiResultObject<HIS_RECEIVING_DETAIL>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_RECEIVING_DETAIL resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisReceivingDetailCreate(param).Create(data);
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
        public ApiResultObject<HIS_RECEIVING_DETAIL> Update(HIS_RECEIVING_DETAIL data)
        {
            ApiResultObject<HIS_RECEIVING_DETAIL> result = new ApiResultObject<HIS_RECEIVING_DETAIL>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_RECEIVING_DETAIL resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisReceivingDetailUpdate(param).Update(data);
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
        public ApiResultObject<HIS_RECEIVING_DETAIL> ChangeLock(long id)
        {
            ApiResultObject<HIS_RECEIVING_DETAIL> result = new ApiResultObject<HIS_RECEIVING_DETAIL>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_RECEIVING_DETAIL resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisReceivingDetailLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_RECEIVING_DETAIL> Lock(long id)
        {
            ApiResultObject<HIS_RECEIVING_DETAIL> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_RECEIVING_DETAIL resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisReceivingDetailLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_RECEIVING_DETAIL> Unlock(long id)
        {
            ApiResultObject<HIS_RECEIVING_DETAIL> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_RECEIVING_DETAIL resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisReceivingDetailLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisReceivingDetailTruncate(param).Truncate(id);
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
