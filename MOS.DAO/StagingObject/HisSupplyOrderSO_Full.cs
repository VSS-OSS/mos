using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisSupplyOrderSO : StagingObjectBase
    {
        public HisSupplyOrderSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_SUPPLY_ORDER, bool>>> listHisSupplyOrderExpression = new List<System.Linq.Expressions.Expression<Func<HIS_SUPPLY_ORDER, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_SUPPLY_ORDER, bool>>> listVHisSupplyOrderExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_SUPPLY_ORDER, bool>>>();
    }
}
