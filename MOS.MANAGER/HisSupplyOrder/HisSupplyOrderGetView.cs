using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSupplyOrder
{
    partial class HisSupplyOrderGet : BusinessBase
    {
        internal List<V_HIS_SUPPLY_ORDER> GetView(HisSupplyOrderViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisSupplyOrderDAO.GetView(filter.Query(), param);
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
