using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisPayFormBankFee
{
    public partial class HisPayFormBankFeeManager : BusinessBase
    {
        public HisPayFormBankFeeManager()
            : base()
        {

        }
        
        public HisPayFormBankFeeManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_PAY_FORM_BANK_FEE>> Get(HisPayFormBankFeeFilterQuery filter)
        {
            ApiResultObject<List<HIS_PAY_FORM_BANK_FEE>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_PAY_FORM_BANK_FEE> resultData = null;
                if (valid)
                {
                    resultData = new HisPayFormBankFeeGet(param).Get(filter);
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
        public ApiResultObject<HIS_PAY_FORM_BANK_FEE> Create(HIS_PAY_FORM_BANK_FEE data)
        {
            ApiResultObject<HIS_PAY_FORM_BANK_FEE> result = new ApiResultObject<HIS_PAY_FORM_BANK_FEE>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_PAY_FORM_BANK_FEE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisPayFormBankFeeCreate(param).Create(data);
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
        public ApiResultObject<HIS_PAY_FORM_BANK_FEE> Update(HIS_PAY_FORM_BANK_FEE data)
        {
            ApiResultObject<HIS_PAY_FORM_BANK_FEE> result = new ApiResultObject<HIS_PAY_FORM_BANK_FEE>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_PAY_FORM_BANK_FEE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisPayFormBankFeeUpdate(param).Update(data);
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
        public ApiResultObject<HIS_PAY_FORM_BANK_FEE> ChangeLock(long id)
        {
            ApiResultObject<HIS_PAY_FORM_BANK_FEE> result = new ApiResultObject<HIS_PAY_FORM_BANK_FEE>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_PAY_FORM_BANK_FEE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisPayFormBankFeeLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_PAY_FORM_BANK_FEE> Lock(long id)
        {
            ApiResultObject<HIS_PAY_FORM_BANK_FEE> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_PAY_FORM_BANK_FEE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisPayFormBankFeeLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_PAY_FORM_BANK_FEE> Unlock(long id)
        {
            ApiResultObject<HIS_PAY_FORM_BANK_FEE> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_PAY_FORM_BANK_FEE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisPayFormBankFeeLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisPayFormBankFeeTruncate(param).Truncate(id);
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
