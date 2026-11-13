using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisCurrencySO : StagingObjectBase
    {
        public HisCurrencySO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_CURRENCY, bool>>> listHisCurrencyExpression = new List<System.Linq.Expressions.Expression<Func<HIS_CURRENCY, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_CURRENCY, bool>>> listVHisCurrencyExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_CURRENCY, bool>>>();
    }
}
