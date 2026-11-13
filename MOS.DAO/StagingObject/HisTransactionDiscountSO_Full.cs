using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisTransactionDiscountSO : StagingObjectBase
    {
        public HisTransactionDiscountSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_TRANSACTION_DISCOUNT, bool>>> listHisTransactionDiscountExpression = new List<System.Linq.Expressions.Expression<Func<HIS_TRANSACTION_DISCOUNT, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_TRANSACTION_DISCOUNT, bool>>> listVHisTransactionDiscountExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_TRANSACTION_DISCOUNT, bool>>>();
    }
}
