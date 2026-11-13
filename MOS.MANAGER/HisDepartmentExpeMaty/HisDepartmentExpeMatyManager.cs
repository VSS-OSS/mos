using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisDepartmentExpeMaty
{
    public partial class HisDepartmentExpeMatyManager : BusinessBase
    {
        public HisDepartmentExpeMatyManager()
            : base()
        {

        }
        
        public HisDepartmentExpeMatyManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_DEPARTMENT_EXPE_MATY>> Get(HisDepartmentExpeMatyFilterQuery filter)
        {
            ApiResultObject<List<HIS_DEPARTMENT_EXPE_MATY>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_DEPARTMENT_EXPE_MATY> resultData = null;
                if (valid)
                {
                    resultData = new HisDepartmentExpeMatyGet(param).Get(filter);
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
        public ApiResultObject<HIS_DEPARTMENT_EXPE_MATY> Create(HIS_DEPARTMENT_EXPE_MATY data)
        {
            ApiResultObject<HIS_DEPARTMENT_EXPE_MATY> result = new ApiResultObject<HIS_DEPARTMENT_EXPE_MATY>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_DEPARTMENT_EXPE_MATY resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisDepartmentExpeMatyCreate(param).Create(data);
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
        public ApiResultObject<HIS_DEPARTMENT_EXPE_MATY> Update(HIS_DEPARTMENT_EXPE_MATY data)
        {
            ApiResultObject<HIS_DEPARTMENT_EXPE_MATY> result = new ApiResultObject<HIS_DEPARTMENT_EXPE_MATY>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_DEPARTMENT_EXPE_MATY resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisDepartmentExpeMatyUpdate(param).Update(data);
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
        public ApiResultObject<HIS_DEPARTMENT_EXPE_MATY> ChangeLock(long id)
        {
            ApiResultObject<HIS_DEPARTMENT_EXPE_MATY> result = new ApiResultObject<HIS_DEPARTMENT_EXPE_MATY>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_DEPARTMENT_EXPE_MATY resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisDepartmentExpeMatyLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_DEPARTMENT_EXPE_MATY> Lock(long id)
        {
            ApiResultObject<HIS_DEPARTMENT_EXPE_MATY> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_DEPARTMENT_EXPE_MATY resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisDepartmentExpeMatyLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_DEPARTMENT_EXPE_MATY> Unlock(long id)
        {
            ApiResultObject<HIS_DEPARTMENT_EXPE_MATY> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_DEPARTMENT_EXPE_MATY resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisDepartmentExpeMatyLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisDepartmentExpeMatyTruncate(param).Truncate(id);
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
