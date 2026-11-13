using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisDiseaseDetailResultSO : StagingObjectBase
    {
        public HisDiseaseDetailResultSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_DISEASE_DETAIL_RESULT, bool>>> listHisDiseaseDetailResultExpression = new List<System.Linq.Expressions.Expression<Func<HIS_DISEASE_DETAIL_RESULT, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_DISEASE_DETAIL_RESULT, bool>>> listVHisDiseaseDetailResultExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_DISEASE_DETAIL_RESULT, bool>>>();
    }
}
