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
        internal List<V_HIS_PAY_FORM_BANK_FEE> GetView(HisPayFormBankFeeViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisPayFormBankFeeDAO.GetView(filter.Query(), param);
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
