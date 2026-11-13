using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisKskMental
{
    public partial class HisKskMentalManager : BusinessBase
    {
        public HisKskMentalManager()
            : base()
        {

        }
        
        public HisKskMentalManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_KSK_MENTAL>> Get(HisKskMentalFilterQuery filter)
        {
            ApiResultObject<List<HIS_KSK_MENTAL>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_KSK_MENTAL> resultData = null;
                if (valid)
                {
                    resultData = new HisKskMentalGet(param).Get(filter);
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
        public ApiResultObject<HIS_KSK_MENTAL> Create(HIS_KSK_MENTAL data)
        {
            ApiResultObject<HIS_KSK_MENTAL> result = new ApiResultObject<HIS_KSK_MENTAL>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_KSK_MENTAL resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisKskMentalCreate(param).Create(data);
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
        public ApiResultObject<HIS_KSK_MENTAL> Update(HIS_KSK_MENTAL data)
        {
            ApiResultObject<HIS_KSK_MENTAL> result = new ApiResultObject<HIS_KSK_MENTAL>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_KSK_MENTAL resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisKskMentalUpdate(param).Update(data);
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
        public ApiResultObject<HIS_KSK_MENTAL> ChangeLock(long id)
        {
            ApiResultObject<HIS_KSK_MENTAL> result = new ApiResultObject<HIS_KSK_MENTAL>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_KSK_MENTAL resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisKskMentalLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_KSK_MENTAL> Lock(long id)
        {
            ApiResultObject<HIS_KSK_MENTAL> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_KSK_MENTAL resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisKskMentalLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_KSK_MENTAL> Unlock(long id)
        {
            ApiResultObject<HIS_KSK_MENTAL> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_KSK_MENTAL resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisKskMentalLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisKskMentalTruncate(param).Truncate(id);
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
