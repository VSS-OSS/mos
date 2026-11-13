using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTransactionReason
{
    partial class HisTransactionReasonGet : BusinessBase
    {
        internal List<V_HIS_TRANSACTION_REASON> GetView(HisTransactionReasonViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisTransactionReasonDAO.GetView(filter.Query(), param);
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
