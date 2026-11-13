using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisSupportRequestSO : StagingObjectBase
    {
        public HisSupportRequestSO()
        {
            listHisSupportRequestExpression.Add(o => (!o.IS_DELETE.HasValue || o.IS_DELETE.Value != (short)1));
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_SUPPORT_REQUEST, bool>>> listHisSupportRequestExpression = new List<System.Linq.Expressions.Expression<Func<HIS_SUPPORT_REQUEST, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_SUPPORT_REQUEST, bool>>> listVHisSupportRequestExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_SUPPORT_REQUEST, bool>>>();
    }
}
