using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisHemodialysisSchedule
{
    public partial class HisHemodialysisScheduleManager : BusinessBase
    {
        public HisHemodialysisScheduleManager()
            : base()
        {

        }
        
        public HisHemodialysisScheduleManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_HEMODIALYSIS_SCHEDULE>> Get(HisHemodialysisScheduleFilterQuery filter)
        {
            ApiResultObject<List<HIS_HEMODIALYSIS_SCHEDULE>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_HEMODIALYSIS_SCHEDULE> resultData = null;
                if (valid)
                {
                    resultData = new HisHemodialysisScheduleGet(param).Get(filter);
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
        public ApiResultObject<HIS_HEMODIALYSIS_SCHEDULE> Create(HIS_HEMODIALYSIS_SCHEDULE data)
        {
            ApiResultObject<HIS_HEMODIALYSIS_SCHEDULE> result = new ApiResultObject<HIS_HEMODIALYSIS_SCHEDULE>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_HEMODIALYSIS_SCHEDULE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisHemodialysisScheduleCreate(param).Create(data);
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
        public ApiResultObject<HIS_HEMODIALYSIS_SCHEDULE> Update(HIS_HEMODIALYSIS_SCHEDULE data)
        {
            ApiResultObject<HIS_HEMODIALYSIS_SCHEDULE> result = new ApiResultObject<HIS_HEMODIALYSIS_SCHEDULE>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_HEMODIALYSIS_SCHEDULE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisHemodialysisScheduleUpdate(param).Update(data);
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
        public ApiResultObject<HIS_HEMODIALYSIS_SCHEDULE> ChangeLock(long id)
        {
            ApiResultObject<HIS_HEMODIALYSIS_SCHEDULE> result = new ApiResultObject<HIS_HEMODIALYSIS_SCHEDULE>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_HEMODIALYSIS_SCHEDULE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisHemodialysisScheduleLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_HEMODIALYSIS_SCHEDULE> Lock(long id)
        {
            ApiResultObject<HIS_HEMODIALYSIS_SCHEDULE> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_HEMODIALYSIS_SCHEDULE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisHemodialysisScheduleLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_HEMODIALYSIS_SCHEDULE> Unlock(long id)
        {
            ApiResultObject<HIS_HEMODIALYSIS_SCHEDULE> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_HEMODIALYSIS_SCHEDULE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisHemodialysisScheduleLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisHemodialysisScheduleTruncate(param).Truncate(id);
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
