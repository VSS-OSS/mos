using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisDiseaseDetailSO : StagingObjectBase
    {
        public HisDiseaseDetailSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_DISEASE_DETAIL, bool>>> listHisDiseaseDetailExpression = new List<System.Linq.Expressions.Expression<Func<HIS_DISEASE_DETAIL, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_DISEASE_DETAIL, bool>>> listVHisDiseaseDetailExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_DISEASE_DETAIL, bool>>>();
    }
}
