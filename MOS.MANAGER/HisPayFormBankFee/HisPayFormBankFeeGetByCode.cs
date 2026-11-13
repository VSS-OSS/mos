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
        internal HIS_PAY_FORM_BANK_FEE GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisPayFormBankFeeFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_PAY_FORM_BANK_FEE GetByCode(string code, HisPayFormBankFeeFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisPayFormBankFeeDAO.GetByCode(code, filter.Query());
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
