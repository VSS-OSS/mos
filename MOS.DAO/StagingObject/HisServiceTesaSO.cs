using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisServiceTesaSO : StagingObjectBase
    {
        public HisServiceTesaSO()
        {
            
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_SERVICE_TESA, bool>>> listHisServiceTesaExpression = new List<System.Linq.Expressions.Expression<Func<HIS_SERVICE_TESA, bool>>>();
    }
}
