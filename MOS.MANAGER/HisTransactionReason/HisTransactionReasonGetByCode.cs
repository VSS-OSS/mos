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
        internal HIS_TRANSACTION_REASON GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisTransactionReasonFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_TRANSACTION_REASON GetByCode(string code, HisTransactionReasonFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisTransactionReasonDAO.GetByCode(code, filter.Query());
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
