using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisMimsInteractionLog
{
    partial class HisMimsInteractionLogGet : BusinessBase
    {
        internal V_HIS_MIMS_INTERACTION_LOG GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisMimsInteractionLogViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_MIMS_INTERACTION_LOG GetViewByCode(string code, HisMimsInteractionLogViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisMimsInteractionLogDAO.GetViewByCode(code, filter.Query());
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
