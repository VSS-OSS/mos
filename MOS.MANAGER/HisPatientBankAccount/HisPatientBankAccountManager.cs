using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using MOS.SDO;

namespace MOS.MANAGER.HisPatientBankAccount
{
    public partial class HisPatientBankAccountManager : BusinessBase
    {
        public HisPatientBankAccountManager()
            : base()
        {

        }
        
        public HisPatientBankAccountManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_PATIENT_BANK_ACCOUNT>> Get(HisPatientBankAccountFilterQuery filter)
        {
            ApiResultObject<List<HIS_PATIENT_BANK_ACCOUNT>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_PATIENT_BANK_ACCOUNT> resultData = null;
                if (valid)
                {
                    resultData = new HisPatientBankAccountGet(param).Get(filter);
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
        public ApiResultObject<HIS_PATIENT_BANK_ACCOUNT> Create(HIS_PATIENT_BANK_ACCOUNT data)
        {
            ApiResultObject<HIS_PATIENT_BANK_ACCOUNT> result = new ApiResultObject<HIS_PATIENT_BANK_ACCOUNT>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_PATIENT_BANK_ACCOUNT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisPatientBankAccountCreate(param).Create(data);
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
        public ApiResultObject<HIS_PATIENT_BANK_ACCOUNT> Update(HIS_PATIENT_BANK_ACCOUNT data)
        {
            ApiResultObject<HIS_PATIENT_BANK_ACCOUNT> result = new ApiResultObject<HIS_PATIENT_BANK_ACCOUNT>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_PATIENT_BANK_ACCOUNT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisPatientBankAccountUpdate(param).Update(data);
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
        public ApiResultObject<HIS_PATIENT_BANK_ACCOUNT> ChangeLock(long id)
        {
            ApiResultObject<HIS_PATIENT_BANK_ACCOUNT> result = new ApiResultObject<HIS_PATIENT_BANK_ACCOUNT>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_PATIENT_BANK_ACCOUNT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisPatientBankAccountLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_PATIENT_BANK_ACCOUNT> Lock(long id)
        {
            ApiResultObject<HIS_PATIENT_BANK_ACCOUNT> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_PATIENT_BANK_ACCOUNT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisPatientBankAccountLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_PATIENT_BANK_ACCOUNT> Unlock(long id)
        {
            ApiResultObject<HIS_PATIENT_BANK_ACCOUNT> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_PATIENT_BANK_ACCOUNT resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisPatientBankAccountLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisPatientBankAccountTruncate(param).Truncate(id);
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
        public ApiResultObject<BankAccountResultSDO> CheckBankAccount(BankAccountSDO data)
        {
            ApiResultObject<BankAccountResultSDO> result = new ApiResultObject<BankAccountResultSDO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                BankAccountResultSDO resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisPatientBankAccountCheckBankAccount(param).Run(data, ref resultData);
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
