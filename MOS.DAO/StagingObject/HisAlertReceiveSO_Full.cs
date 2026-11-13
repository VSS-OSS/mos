using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisAlertReceiveSO : StagingObjectBase
    {
        public HisAlertReceiveSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_ALERT_RECEIVE, bool>>> listHisAlertReceiveExpression = new List<System.Linq.Expressions.Expression<Func<HIS_ALERT_RECEIVE, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_ALERT_RECEIVE, bool>>> listVHisAlertReceiveExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_ALERT_RECEIVE, bool>>>();
    }
}
