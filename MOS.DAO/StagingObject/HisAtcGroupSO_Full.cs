using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisAtcGroupSO : StagingObjectBase
    {
        public HisAtcGroupSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_ATC_GROUP, bool>>> listHisAtcGroupExpression = new List<System.Linq.Expressions.Expression<Func<HIS_ATC_GROUP, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_ATC_GROUP, bool>>> listVHisAtcGroupExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_ATC_GROUP, bool>>>();
    }
}
