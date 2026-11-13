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
        internal V_HIS_SUPPLY_ORDER GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisSupplyOrderViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_SUPPLY_ORDER GetViewByCode(string code, HisSupplyOrderViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisSupplyOrderDAO.GetViewByCode(code, filter.Query());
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
