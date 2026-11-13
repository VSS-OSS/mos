using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisConsultPackage
{
    public partial class HisConsultPackageManager : BusinessBase
    {
        public HisConsultPackageManager()
            : base()
        {

        }
        
        public HisConsultPackageManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_CONSULT_PACKAGE>> Get(HisConsultPackageFilterQuery filter)
        {
            ApiResultObject<List<HIS_CONSULT_PACKAGE>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_CONSULT_PACKAGE> resultData = null;
                if (valid)
                {
                    resultData = new HisConsultPackageGet(param).Get(filter);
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
        public ApiResultObject<HIS_CONSULT_PACKAGE> Create(HIS_CONSULT_PACKAGE data)
        {
            ApiResultObject<HIS_CONSULT_PACKAGE> result = new ApiResultObject<HIS_CONSULT_PACKAGE>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_CONSULT_PACKAGE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisConsultPackageCreate(param).Create(data);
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
        public ApiResultObject<HIS_CONSULT_PACKAGE> Update(HIS_CONSULT_PACKAGE data)
        {
            ApiResultObject<HIS_CONSULT_PACKAGE> result = new ApiResultObject<HIS_CONSULT_PACKAGE>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_CONSULT_PACKAGE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisConsultPackageUpdate(param).Update(data);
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
        public ApiResultObject<HIS_CONSULT_PACKAGE> ChangeLock(long id)
        {
            ApiResultObject<HIS_CONSULT_PACKAGE> result = new ApiResultObject<HIS_CONSULT_PACKAGE>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_CONSULT_PACKAGE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisConsultPackageLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_CONSULT_PACKAGE> Lock(long id)
        {
            ApiResultObject<HIS_CONSULT_PACKAGE> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_CONSULT_PACKAGE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisConsultPackageLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_CONSULT_PACKAGE> Unlock(long id)
        {
            ApiResultObject<HIS_CONSULT_PACKAGE> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_CONSULT_PACKAGE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisConsultPackageLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisConsultPackageTruncate(param).Truncate(id);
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
