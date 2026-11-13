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
        internal V_HIS_TRANSACTION_REASON GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisTransactionReasonViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_TRANSACTION_REASON GetViewByCode(string code, HisTransactionReasonViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisTransactionReasonDAO.GetViewByCode(code, filter.Query());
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
