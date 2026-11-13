using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisProductInfoSO : StagingObjectBase
    {
        public HisProductInfoSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_PRODUCT_INFO, bool>>> listHisProductInfoExpression = new List<System.Linq.Expressions.Expression<Func<HIS_PRODUCT_INFO, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_PRODUCT_INFO, bool>>> listVHisProductInfoExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_PRODUCT_INFO, bool>>>();
    }
}
