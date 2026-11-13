using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisConsultPackageSO : StagingObjectBase
    {
        public HisConsultPackageSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_CONSULT_PACKAGE, bool>>> listHisConsultPackageExpression = new List<System.Linq.Expressions.Expression<Func<HIS_CONSULT_PACKAGE, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_CONSULT_PACKAGE, bool>>> listVHisConsultPackageExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_CONSULT_PACKAGE, bool>>>();
    }
}
