using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisKskProfile
{
    public partial class HisKskProfileManager : BusinessBase
    {
        public HisKskProfileManager()
            : base()
        {

        }
        
        public HisKskProfileManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_KSK_PROFILE>> Get(HisKskProfileFilterQuery filter)
        {
            ApiResultObject<List<HIS_KSK_PROFILE>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_KSK_PROFILE> resultData = null;
                if (valid)
                {
                    resultData = new HisKskProfileGet(param).Get(filter);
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
        public ApiResultObject<HisKskProfileFullSDO> GetFull(HisKskProfileFilterQuery filter)
        {
            ApiResultObject<HisKskProfileFullSDO> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                HisKskProfileFullSDO resultData = null;
                if (valid)
                {
                    resultData = new HisKskProfileGetFull(param).Get(filter);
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
        public ApiResultObject<HIS_KSK_PROFILE> Create(HIS_KSK_PROFILE data)
        {
            ApiResultObject<HIS_KSK_PROFILE> result = new ApiResultObject<HIS_KSK_PROFILE>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_KSK_PROFILE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisKskProfileCreate(param).Create(data);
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
        public ApiResultObject<HIS_KSK_PROFILE> Update(HIS_KSK_PROFILE data)
        {
            ApiResultObject<HIS_KSK_PROFILE> result = new ApiResultObject<HIS_KSK_PROFILE>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_KSK_PROFILE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisKskProfileUpdate(param).Update(data);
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
        public ApiResultObject<HIS_KSK_PROFILE> ChangeLock(long id)
        {
            ApiResultObject<HIS_KSK_PROFILE> result = new ApiResultObject<HIS_KSK_PROFILE>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_KSK_PROFILE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisKskProfileLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_KSK_PROFILE> Lock(long id)
        {
            ApiResultObject<HIS_KSK_PROFILE> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_KSK_PROFILE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisKskProfileLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_KSK_PROFILE> Unlock(long id)
        {
            ApiResultObject<HIS_KSK_PROFILE> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_KSK_PROFILE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisKskProfileLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisKskProfileTruncate(param).Truncate(id);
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
        public ApiResultObject<HisKskProfileExamSDO> SaveExam(HisKskProfileExamSDO data)
        {
            ApiResultObject<HisKskProfileExamSDO> result = new ApiResultObject<HisKskProfileExamSDO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                // CHO PHEP luu khi client KHONG gui HIS_KSK_GENERAL (chi luu tiem chung + ho so):
                // anchor SERVICE_REQ_ID se duoc suy tu HIS_KSK_PROFILE / vaccination trong HisKskProfileSaveExam.
                HisKskProfileExamSDO resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    resultData = new HisKskProfileSaveExam(param).Save(data);
                    isSuccess = IsNotNull(resultData);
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
    }
}
