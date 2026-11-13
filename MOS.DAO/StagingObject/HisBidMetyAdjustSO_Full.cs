using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisBidMetyAdjustSO : StagingObjectBase
    {
        public HisBidMetyAdjustSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_BID_METY_ADJUST, bool>>> listHisBidMetyAdjustExpression = new List<System.Linq.Expressions.Expression<Func<HIS_BID_METY_ADJUST, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_BID_METY_ADJUST, bool>>> listVHisBidMetyAdjustExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_BID_METY_ADJUST, bool>>>();
    }
}
