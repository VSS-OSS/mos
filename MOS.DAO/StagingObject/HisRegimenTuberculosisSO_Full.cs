using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisRegimenTuberculosisSO : StagingObjectBase
    {
        public HisRegimenTuberculosisSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_REGIMEN_TUBERCULOSIS, bool>>> listHisRegimenTuberculosisExpression = new List<System.Linq.Expressions.Expression<Func<HIS_REGIMEN_TUBERCULOSIS, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_REGIMEN_TUBERCULOSIS, bool>>> listVHisRegimenTuberculosisExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_REGIMEN_TUBERCULOSIS, bool>>>();
    }
}
