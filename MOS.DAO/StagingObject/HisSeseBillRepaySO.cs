using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisSeseBillRepaySO : StagingObjectBase
    {
        public HisSeseBillRepaySO()
        {
            
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_SESE_BILL_REPAY, bool>>> listHisSeseBillRepayExpression = new List<System.Linq.Expressions.Expression<Func<HIS_SESE_BILL_REPAY, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_SESE_BILL_REPAY, bool>>> listVHisSeseBillRepayExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_SESE_BILL_REPAY, bool>>>();
    }
}
