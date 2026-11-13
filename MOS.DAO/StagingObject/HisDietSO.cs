using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisDietSO : StagingObjectBase
    {
        public HisDietSO()
        {
            
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_DIET, bool>>> listHisDietExpression = new List<System.Linq.Expressions.Expression<Func<HIS_DIET, bool>>>();
    }
}
