using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisTuberculosisTreatSO : StagingObjectBase
    {
        public HisTuberculosisTreatSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_TUBERCULOSIS_TREAT, bool>>> listHisTuberculosisTreatExpression = new List<System.Linq.Expressions.Expression<Func<HIS_TUBERCULOSIS_TREAT, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_TUBERCULOSIS_TREAT, bool>>> listVHisTuberculosisTreatExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_TUBERCULOSIS_TREAT, bool>>>();
    }
}
