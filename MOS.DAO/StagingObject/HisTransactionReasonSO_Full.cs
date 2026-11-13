using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisTransactionReasonSO : StagingObjectBase
    {
        public HisTransactionReasonSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_TRANSACTION_REASON, bool>>> listHisTransactionReasonExpression = new List<System.Linq.Expressions.Expression<Func<HIS_TRANSACTION_REASON, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_TRANSACTION_REASON, bool>>> listVHisTransactionReasonExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_TRANSACTION_REASON, bool>>>();
    }
}
