using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisAlertDepartment
{
    public partial class HisAlertDepartmentManager : BusinessBase
    {
        public HisAlertDepartmentManager()
            : base()
        {

        }
        
        public HisAlertDepartmentManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_ALERT_DEPARTMENT>> Get(HisAlertDepartmentFilterQuery filter)
        {
            ApiResultObject<List<HIS_ALERT_DEPARTMENT>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_ALERT_DEPARTMENT> resultData = null;
                if (valid)
                {
                    resultData = new HisAlertDepartmentGet(param).Get(filter);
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
        public ApiResultObject<HIS_ALERT_DEPARTMENT> Create(HIS_ALERT_DEPARTMENT data)
        {
            ApiResultObject<HIS_ALERT_DEPARTMENT> result = new ApiResultObject<HIS_ALERT_DEPARTMENT>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_ALERT_DEPARTMENT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisAlertDepartmentCreate(param).Create(data);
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
        public ApiResultObject<List<HIS_ALERT_DEPARTMENT>> CreateList(List<HIS_ALERT_DEPARTMENT> data)
        {
            ApiResultObject<List<HIS_ALERT_DEPARTMENT>> result = new ApiResultObject<List<HIS_ALERT_DEPARTMENT>>(null);

            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                List<HIS_ALERT_DEPARTMENT> resultData = null;
                if (valid && new HisAlertDepartmentCreate(param).CreateList(data))
                {
                    resultData = data;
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
        public ApiResultObject<HIS_ALERT_DEPARTMENT> Update(HIS_ALERT_DEPARTMENT data)
        {
            ApiResultObject<HIS_ALERT_DEPARTMENT> result = new ApiResultObject<HIS_ALERT_DEPARTMENT>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_ALERT_DEPARTMENT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisAlertDepartmentUpdate(param).Update(data);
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
        public ApiResultObject<List<HIS_ALERT_DEPARTMENT>> UpdateList(List<HIS_ALERT_DEPARTMENT> data)
        {
            ApiResultObject<List<HIS_ALERT_DEPARTMENT>> result = new ApiResultObject<List<HIS_ALERT_DEPARTMENT>>(null);

            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                List<HIS_ALERT_DEPARTMENT> resultData = null;
                if (valid && new HisAlertDepartmentUpdate(param).UpdateList(data))
                {
                    resultData = data;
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
        public ApiResultObject<HIS_ALERT_DEPARTMENT> ChangeLock(long id)
        {
            ApiResultObject<HIS_ALERT_DEPARTMENT> result = new ApiResultObject<HIS_ALERT_DEPARTMENT>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_ALERT_DEPARTMENT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisAlertDepartmentLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_ALERT_DEPARTMENT> Lock(long id)
        {
            ApiResultObject<HIS_ALERT_DEPARTMENT> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_ALERT_DEPARTMENT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisAlertDepartmentLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_ALERT_DEPARTMENT> Unlock(long id)
        {
            ApiResultObject<HIS_ALERT_DEPARTMENT> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_ALERT_DEPARTMENT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisAlertDepartmentLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisAlertDepartmentTruncate(param).Truncate(id);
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
                    resultData = new HisAlertDepartmentTruncate(param).TruncateList(ids);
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
