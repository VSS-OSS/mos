using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisCustomerSourceSO : StagingObjectBase
    {
        public HisCustomerSourceSO()
        {
            
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_CUSTOMER_SOURCE, bool>>> listHisCustomerSourceExpression = new List<System.Linq.Expressions.Expression<Func<HIS_CUSTOMER_SOURCE, bool>>>();
    }
}
