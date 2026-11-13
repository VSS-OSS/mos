using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisTransactionPayformSO : StagingObjectBase
    {
        public HisTransactionPayformSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_TRANSACTION_PAYFORM, bool>>> listHisTransactionPayformExpression = new List<System.Linq.Expressions.Expression<Func<HIS_TRANSACTION_PAYFORM, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_TRANSACTION_PAYFORM, bool>>> listVHisTransactionPayformExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_TRANSACTION_PAYFORM, bool>>>();
    }
}
