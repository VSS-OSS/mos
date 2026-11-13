using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisSereServDiscountSO : StagingObjectBase
    {
        public HisSereServDiscountSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_SERE_SERV_DISCOUNT, bool>>> listHisSereServDiscountExpression = new List<System.Linq.Expressions.Expression<Func<HIS_SERE_SERV_DISCOUNT, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_SERE_SERV_DISCOUNT, bool>>> listVHisSereServDiscountExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_SERE_SERV_DISCOUNT, bool>>>();
    }
}
