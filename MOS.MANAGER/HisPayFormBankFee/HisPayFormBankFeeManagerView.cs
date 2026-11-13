using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisPayFormBankFee
{
    public partial class HisPayFormBankFeeManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_PAY_FORM_BANK_FEE>> GetView(HisPayFormBankFeeViewFilterQuery filter)
        {
            ApiResultObject<List<V_HIS_PAY_FORM_BANK_FEE>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_PAY_FORM_BANK_FEE> resultData = null;
                if (valid)
                {
                    resultData = new HisPayFormBankFeeGet(param).GetView(filter);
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
