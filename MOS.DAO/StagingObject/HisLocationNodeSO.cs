using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisLocationNodeSO : StagingObjectBase
    {
        public HisLocationNodeSO()
        {
            
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_LOCATION_NODE, bool>>> listHisLocationNodeExpression = new List<System.Linq.Expressions.Expression<Func<HIS_LOCATION_NODE, bool>>>();
    }
}
