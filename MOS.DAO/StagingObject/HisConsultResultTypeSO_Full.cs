using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisConsultResultTypeSO : StagingObjectBase
    {
        public HisConsultResultTypeSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_CONSULT_RESULT_TYPE, bool>>> listHisConsultResultTypeExpression = new List<System.Linq.Expressions.Expression<Func<HIS_CONSULT_RESULT_TYPE, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_CONSULT_RESULT_TYPE, bool>>> listVHisConsultResultTypeExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_CONSULT_RESULT_TYPE, bool>>>();
    }
}
