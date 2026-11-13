using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisBidFormSO : StagingObjectBase
    {
        public HisBidFormSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_BID_FORM, bool>>> listHisBidFormExpression = new List<System.Linq.Expressions.Expression<Func<HIS_BID_FORM, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_BID_FORM, bool>>> listVHisBidFormExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_BID_FORM, bool>>>();
    }
}
