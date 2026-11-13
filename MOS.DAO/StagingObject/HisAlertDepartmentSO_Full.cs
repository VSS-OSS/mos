using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisAlertDepartmentSO : StagingObjectBase
    {
        public HisAlertDepartmentSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_ALERT_DEPARTMENT, bool>>> listHisAlertDepartmentExpression = new List<System.Linq.Expressions.Expression<Func<HIS_ALERT_DEPARTMENT, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_ALERT_DEPARTMENT, bool>>> listVHisAlertDepartmentExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_ALERT_DEPARTMENT, bool>>>();
    }
}
