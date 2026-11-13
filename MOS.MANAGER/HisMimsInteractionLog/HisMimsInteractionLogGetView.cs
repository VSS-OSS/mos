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
        internal List<V_HIS_MIMS_INTERACTION_LOG> GetView(HisMimsInteractionLogViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisMimsInteractionLogDAO.GetView(filter.Query(), param);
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
