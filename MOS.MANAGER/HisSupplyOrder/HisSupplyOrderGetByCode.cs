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
        internal HIS_SUPPLY_ORDER GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisSupplyOrderFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_SUPPLY_ORDER GetByCode(string code, HisSupplyOrderFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisSupplyOrderDAO.GetByCode(code, filter.Query());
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
