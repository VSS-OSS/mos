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
        internal V_HIS_TRANSACTION_PAYFORM GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisTransactionPayformViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_TRANSACTION_PAYFORM GetViewByCode(string code, HisTransactionPayformViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisTransactionPayformDAO.GetViewByCode(code, filter.Query());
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
