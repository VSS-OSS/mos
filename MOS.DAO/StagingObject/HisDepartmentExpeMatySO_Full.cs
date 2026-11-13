using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisDepartmentExpeMatySO : StagingObjectBase
    {
        public HisDepartmentExpeMatySO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_DEPARTMENT_EXPE_MATY, bool>>> listHisDepartmentExpeMatyExpression = new List<System.Linq.Expressions.Expression<Func<HIS_DEPARTMENT_EXPE_MATY, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_DEPARTMENT_EXPE_MATY, bool>>> listVHisDepartmentExpeMatyExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_DEPARTMENT_EXPE_MATY, bool>>>();
    }
}
