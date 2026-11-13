using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisKskRelationSO : StagingObjectBase
    {
        public HisKskRelationSO()
        {

        }

        public List<System.Linq.Expressions.Expression<Func<HIS_KSK_RELATION, bool>>> listHisKskRelationExpression = new List<System.Linq.Expressions.Expression<Func<HIS_KSK_RELATION, bool>>>();
    }
}
