using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisReceivingReportSO : StagingObjectBase
    {
        public HisReceivingReportSO()
        {
            
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_RECEIVING_REPORT, bool>>> listHisReceivingReportExpression = new List<System.Linq.Expressions.Expression<Func<HIS_RECEIVING_REPORT, bool>>>();
    }
}
