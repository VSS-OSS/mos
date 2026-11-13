using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisLocationNode
{
    partial class HisLocationNodeGet : BusinessBase
    {
        internal List<V_HIS_LOCATION_NODE> GetView(HisLocationNodeViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisLocationNodeDAO.GetView(filter.Query(), param);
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
