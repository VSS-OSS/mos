using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisStockDataErrorSO : StagingObjectBase
    {
        public HisStockDataErrorSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_STOCK_DATA_ERROR, bool>>> listHisStockDataErrorExpression = new List<System.Linq.Expressions.Expression<Func<HIS_STOCK_DATA_ERROR, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_STOCK_DATA_ERROR, bool>>> listVHisStockDataErrorExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_STOCK_DATA_ERROR, bool>>>();
    }
}
