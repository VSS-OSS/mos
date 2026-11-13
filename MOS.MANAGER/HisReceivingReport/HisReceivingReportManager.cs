using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisReceivingReport
{
    public partial class HisReceivingReportManager : BusinessBase
    {
        public HisReceivingReportManager()
            : base()
        {

        }
        
        public HisReceivingReportManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_RECEIVING_REPORT>> Get(HisReceivingReportFilterQuery filter)
        {
            ApiResultObject<List<HIS_RECEIVING_REPORT>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_RECEIVING_REPORT> resultData = null;
                if (valid)
                {
                    resultData = new HisReceivingReportGet(param).Get(filter);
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
        public ApiResultObject<HIS_RECEIVING_REPORT> Create(HIS_RECEIVING_REPORT data)
        {
            ApiResultObject<HIS_RECEIVING_REPORT> result = new ApiResultObject<HIS_RECEIVING_REPORT>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_RECEIVING_REPORT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisReceivingReportCreate(param).Create(data);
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
        public ApiResultObject<HIS_RECEIVING_REPORT> Update(HIS_RECEIVING_REPORT data)
        {
            ApiResultObject<HIS_RECEIVING_REPORT> result = new ApiResultObject<HIS_RECEIVING_REPORT>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_RECEIVING_REPORT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisReceivingReportUpdate(param).Update(data);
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
        public ApiResultObject<HIS_RECEIVING_REPORT> ChangeLock(long id)
        {
            ApiResultObject<HIS_RECEIVING_REPORT> result = new ApiResultObject<HIS_RECEIVING_REPORT>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_RECEIVING_REPORT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisReceivingReportLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_RECEIVING_REPORT> Lock(long id)
        {
            ApiResultObject<HIS_RECEIVING_REPORT> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_RECEIVING_REPORT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisReceivingReportLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_RECEIVING_REPORT> Unlock(long id)
        {
            ApiResultObject<HIS_RECEIVING_REPORT> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_RECEIVING_REPORT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisReceivingReportLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisReceivingReportTruncate(param).Truncate(id);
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
