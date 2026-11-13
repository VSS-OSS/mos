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
        internal List<V_HIS_TRANSACTION_PAYFORM> GetView(HisTransactionPayformViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisTransactionPayformDAO.GetView(filter.Query(), param);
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
