using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisServiceConsultSO : StagingObjectBase
    {
        public HisServiceConsultSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_SERVICE_CONSULT, bool>>> listHisServiceConsultExpression = new List<System.Linq.Expressions.Expression<Func<HIS_SERVICE_CONSULT, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_SERVICE_CONSULT, bool>>> listVHisServiceConsultExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_SERVICE_CONSULT, bool>>>();
    }
}
