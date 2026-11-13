using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisServiceExclusiveSO : StagingObjectBase
    {
        public HisServiceExclusiveSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_SERVICE_EXCLUSIVE, bool>>> listHisServiceExclusiveExpression = new List<System.Linq.Expressions.Expression<Func<HIS_SERVICE_EXCLUSIVE, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_SERVICE_EXCLUSIVE, bool>>> listVHisServiceExclusiveExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_SERVICE_EXCLUSIVE, bool>>>();
    }
}
