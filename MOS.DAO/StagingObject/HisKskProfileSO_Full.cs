using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisKskProfileSO : StagingObjectBase
    {
        public HisKskProfileSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_KSK_PROFILE, bool>>> listHisKskProfileExpression = new List<System.Linq.Expressions.Expression<Func<HIS_KSK_PROFILE, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_KSK_PROFILE, bool>>> listVHisKskProfileExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_KSK_PROFILE, bool>>>();
    }
}
