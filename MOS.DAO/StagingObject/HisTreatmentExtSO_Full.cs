using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisTreatmentExtSO : StagingObjectBase
    {
        public HisTreatmentExtSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_TREATMENT_EXT, bool>>> listHisTreatmentExtExpression = new List<System.Linq.Expressions.Expression<Func<HIS_TREATMENT_EXT, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_TREATMENT_EXT, bool>>> listVHisTreatmentExtExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_TREATMENT_EXT, bool>>>();
    }
}
