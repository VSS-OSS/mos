using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisCareerTitle
{
    public partial class HisCareerTitleManager : BusinessBase
    {
        public HisCareerTitleManager()
            : base()
        {

        }
        
        public HisCareerTitleManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_CAREER_TITLE>> Get(HisCareerTitleFilterQuery filter)
        {
            ApiResultObject<List<HIS_CAREER_TITLE>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_CAREER_TITLE> resultData = null;
                if (valid)
                {
                    resultData = new HisCareerTitleGet(param).Get(filter);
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
        public ApiResultObject<HIS_CAREER_TITLE> Create(HIS_CAREER_TITLE data)
        {
            ApiResultObject<HIS_CAREER_TITLE> result = new ApiResultObject<HIS_CAREER_TITLE>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_CAREER_TITLE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisCareerTitleCreate(param).Create(data);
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
        public ApiResultObject<HIS_CAREER_TITLE> Update(HIS_CAREER_TITLE data)
        {
            ApiResultObject<HIS_CAREER_TITLE> result = new ApiResultObject<HIS_CAREER_TITLE>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_CAREER_TITLE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisCareerTitleUpdate(param).Update(data);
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
        public ApiResultObject<HIS_CAREER_TITLE> ChangeLock(long id)
        {
            ApiResultObject<HIS_CAREER_TITLE> result = new ApiResultObject<HIS_CAREER_TITLE>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_CAREER_TITLE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisCareerTitleLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_CAREER_TITLE> Lock(long id)
        {
            ApiResultObject<HIS_CAREER_TITLE> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_CAREER_TITLE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisCareerTitleLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_CAREER_TITLE> Unlock(long id)
        {
            ApiResultObject<HIS_CAREER_TITLE> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_CAREER_TITLE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisCareerTitleLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisCareerTitleTruncate(param).Truncate(id);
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
