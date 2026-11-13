using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisFundAllocationDtSO : StagingObjectBase
    {
        public HisFundAllocationDtSO()
        {
            
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_FUND_ALLOCATION_DT, bool>>> listHisFundAllocationDtExpression = new List<System.Linq.Expressions.Expression<Func<HIS_FUND_ALLOCATION_DT, bool>>>();
    }
}
