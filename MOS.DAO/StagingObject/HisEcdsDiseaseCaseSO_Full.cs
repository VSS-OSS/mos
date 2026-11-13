using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisEcdsDiseaseCaseSO : StagingObjectBase
    {
        public HisEcdsDiseaseCaseSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_ECDS_DISEASE_CASE, bool>>> listHisEcdsDiseaseCaseExpression = new List<System.Linq.Expressions.Expression<Func<HIS_ECDS_DISEASE_CASE, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_ECDS_DISEASE_CASE, bool>>> listVHisEcdsDiseaseCaseExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_ECDS_DISEASE_CASE, bool>>>();
    }
}
