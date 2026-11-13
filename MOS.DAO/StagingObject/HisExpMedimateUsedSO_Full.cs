using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisExpMedimateUsedSO : StagingObjectBase
    {
        public HisExpMedimateUsedSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_EXP_MEDIMATE_USED, bool>>> listHisExpMedimateUsedExpression = new List<System.Linq.Expressions.Expression<Func<HIS_EXP_MEDIMATE_USED, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_EXP_MEDIMATE_USED, bool>>> listVHisExpMedimateUsedExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_EXP_MEDIMATE_USED, bool>>>();
    }
}
