using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisHolidayPoliciesSO : StagingObjectBase
    {
        public HisHolidayPoliciesSO()
        {
            
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_HOLIDAY_POLICIES, bool>>> listHisHolidayPoliciesExpression = new List<System.Linq.Expressions.Expression<Func<HIS_HOLIDAY_POLICIES, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_HOLIDAY_POLICIES, bool>>> listVHisHolidayPoliciesExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_HOLIDAY_POLICIES, bool>>>();
    }
}
