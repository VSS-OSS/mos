using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisSupplyOrderDetailSO : StagingObjectBase
    {
        public HisSupplyOrderDetailSO()
        {
            
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_SUPPLY_ORDER_DETAIL, bool>>> listHisSupplyOrderDetailExpression = new List<System.Linq.Expressions.Expression<Func<HIS_SUPPLY_ORDER_DETAIL, bool>>>();
    }
}
