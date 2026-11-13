using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisPatientBankAccount
{
    public partial class HisPatientBankAccountManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_PATIENT_BANK_ACCOUNT>> GetView(HisPatientBankAccountViewFilterQuery filter)
        {
            ApiResultObject<List<V_HIS_PATIENT_BANK_ACCOUNT>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_PATIENT_BANK_ACCOUNT> resultData = null;
                if (valid)
                {
                    resultData = new HisPatientBankAccountGet(param).GetView(filter);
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
    }
}
