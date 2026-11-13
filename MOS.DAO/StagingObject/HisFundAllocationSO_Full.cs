using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisFundAllocationSO : StagingObjectBase
    {
        public HisFundAllocationSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_FUND_ALLOCATION, bool>>> listHisFundAllocationExpression = new List<System.Linq.Expressions.Expression<Func<HIS_FUND_ALLOCATION, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_FUND_ALLOCATION, bool>>> listVHisFundAllocationExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_FUND_ALLOCATION, bool>>>();
    }
}
