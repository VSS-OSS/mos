using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSupplyOrderDetail
{
    partial class HisSupplyOrderDetailGet : BusinessBase
    {
        internal HisSupplyOrderDetailGet()
            : base()
        {

        }

        internal HisSupplyOrderDetailGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_SUPPLY_ORDER_DETAIL> Get(HisSupplyOrderDetailFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisSupplyOrderDetailDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_SUPPLY_ORDER_DETAIL GetById(long id)
        {
            try
            {
                return GetById(id, new HisSupplyOrderDetailFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_SUPPLY_ORDER_DETAIL GetById(long id, HisSupplyOrderDetailFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisSupplyOrderDetailDAO.GetById(id, filter.Query());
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
