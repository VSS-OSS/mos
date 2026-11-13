using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisOverdoseReason
{
    partial class HisOverdoseReasonGet : BusinessBase
    {
        internal List<V_HIS_OVERDOSE_REASON> GetView(HisOverdoseReasonViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisOverdoseReasonDAO.GetView(filter.Query(), param);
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
