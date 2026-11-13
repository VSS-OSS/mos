using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisOverdoseReasonSO : StagingObjectBase
    {
        public HisOverdoseReasonSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_OVERDOSE_REASON, bool>>> listHisOverdoseReasonExpression = new List<System.Linq.Expressions.Expression<Func<HIS_OVERDOSE_REASON, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_OVERDOSE_REASON, bool>>> listVHisOverdoseReasonExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_OVERDOSE_REASON, bool>>>();
    }
}
