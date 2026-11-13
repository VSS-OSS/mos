using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisGoodsTypeSO : StagingObjectBase
    {
        public HisGoodsTypeSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_GOODS_TYPE, bool>>> listHisGoodsTypeExpression = new List<System.Linq.Expressions.Expression<Func<HIS_GOODS_TYPE, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_GOODS_TYPE, bool>>> listVHisGoodsTypeExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_GOODS_TYPE, bool>>>();
    }
}
