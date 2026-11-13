using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisGfrAlertLogSO : StagingObjectBase
    {
        public HisGfrAlertLogSO()
        {
            
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_GFR_ALERT_LOG, bool>>> listHisGfrAlertLogExpression = new List<System.Linq.Expressions.Expression<Func<HIS_GFR_ALERT_LOG, bool>>>();
    }
}
