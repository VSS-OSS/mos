using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTransactionPayform
{
    partial class HisTransactionPayformGet : BusinessBase
    {
        internal HIS_TRANSACTION_PAYFORM GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisTransactionPayformFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_TRANSACTION_PAYFORM GetByCode(string code, HisTransactionPayformFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisTransactionPayformDAO.GetByCode(code, filter.Query());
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
