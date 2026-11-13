using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisBidMatyAdjustSO : StagingObjectBase
    {
        public HisBidMatyAdjustSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_BID_MATY_ADJUST, bool>>> listHisBidMatyAdjustExpression = new List<System.Linq.Expressions.Expression<Func<HIS_BID_MATY_ADJUST, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_BID_MATY_ADJUST, bool>>> listVHisBidMatyAdjustExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_BID_MATY_ADJUST, bool>>>();
    }
}
