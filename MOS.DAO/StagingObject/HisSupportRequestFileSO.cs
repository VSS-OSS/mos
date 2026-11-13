using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisSupportRequestFileSO : StagingObjectBase
    {
        public HisSupportRequestFileSO()
        {
            listHisSupportRequestFileExpression.Add(o => (!o.IS_DELETE.HasValue || o.IS_DELETE.Value != (short)1));
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_SUPPORT_REQUEST_FILE, bool>>> listHisSupportRequestFileExpression = new List<System.Linq.Expressions.Expression<Func<HIS_SUPPORT_REQUEST_FILE, bool>>>();
    }
}
