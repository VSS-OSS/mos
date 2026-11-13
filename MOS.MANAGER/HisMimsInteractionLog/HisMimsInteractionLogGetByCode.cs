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
        internal HIS_MIMS_INTERACTION_LOG GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisMimsInteractionLogFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_MIMS_INTERACTION_LOG GetByCode(string code, HisMimsInteractionLogFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisMimsInteractionLogDAO.GetByCode(code, filter.Query());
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
