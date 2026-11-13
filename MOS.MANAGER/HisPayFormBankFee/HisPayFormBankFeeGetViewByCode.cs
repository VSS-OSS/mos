using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisPayFormBankFee
{
    partial class HisPayFormBankFeeGet : BusinessBase
    {
        internal V_HIS_PAY_FORM_BANK_FEE GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisPayFormBankFeeViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_PAY_FORM_BANK_FEE GetViewByCode(string code, HisPayFormBankFeeViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisPayFormBankFeeDAO.GetViewByCode(code, filter.Query());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }
    }
}
