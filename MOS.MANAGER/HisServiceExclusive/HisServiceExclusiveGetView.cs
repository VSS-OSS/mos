using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisServiceExclusive
{
    partial class HisServiceExclusiveGet : BusinessBase
    {
        internal List<V_HIS_SERVICE_EXCLUSIVE> GetView(HisServiceExclusiveViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisServiceExclusiveDAO.GetView(filter.Query(), param);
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
