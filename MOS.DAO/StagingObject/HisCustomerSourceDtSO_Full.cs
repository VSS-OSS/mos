using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisCustomerSourceDtSO : StagingObjectBase
    {
        public HisCustomerSourceDtSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_CUSTOMER_SOURCE_DT, bool>>> listHisCustomerSourceDtExpression = new List<System.Linq.Expressions.Expression<Func<HIS_CUSTOMER_SOURCE_DT, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_CUSTOMER_SOURCE_DT, bool>>> listVHisCustomerSourceDtExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_CUSTOMER_SOURCE_DT, bool>>>();
    }
}
