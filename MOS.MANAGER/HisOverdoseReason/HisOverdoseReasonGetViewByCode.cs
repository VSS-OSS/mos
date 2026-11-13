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
        internal V_HIS_OVERDOSE_REASON GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisOverdoseReasonViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_OVERDOSE_REASON GetViewByCode(string code, HisOverdoseReasonViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisOverdoseReasonDAO.GetViewByCode(code, filter.Query());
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
