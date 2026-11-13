using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisInteractionReason
{
    partial class HisInteractionReasonGet : BusinessBase
    {
        internal V_HIS_INTERACTION_REASON GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisInteractionReasonViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_INTERACTION_REASON GetViewByCode(string code, HisInteractionReasonViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisInteractionReasonDAO.GetViewByCode(code, filter.Query());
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
