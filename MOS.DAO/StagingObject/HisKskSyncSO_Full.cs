using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisKskSyncSO : StagingObjectBase
    {
        public HisKskSyncSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_KSK_SYNC, bool>>> listHisKskSyncExpression = new List<System.Linq.Expressions.Expression<Func<HIS_KSK_SYNC, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_KSK_SYNC, bool>>> listVHisKskSyncExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_KSK_SYNC, bool>>>();
    }
}
