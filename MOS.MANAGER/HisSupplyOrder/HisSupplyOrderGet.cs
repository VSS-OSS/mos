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
        internal HisSupplyOrderGet()
            : base()
        {

        }

        internal HisSupplyOrderGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_SUPPLY_ORDER> Get(HisSupplyOrderFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisSupplyOrderDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_SUPPLY_ORDER GetById(long id)
        {
            try
            {
                return GetById(id, new HisSupplyOrderFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_SUPPLY_ORDER GetById(long id, HisSupplyOrderFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisSupplyOrderDAO.GetById(id, filter.Query());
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
