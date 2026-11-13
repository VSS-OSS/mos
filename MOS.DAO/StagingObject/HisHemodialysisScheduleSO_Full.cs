using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisHemodialysisScheduleSO : StagingObjectBase
    {
        public HisHemodialysisScheduleSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_HEMODIALYSIS_SCHEDULE, bool>>> listHisHemodialysisScheduleExpression = new List<System.Linq.Expressions.Expression<Func<HIS_HEMODIALYSIS_SCHEDULE, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_HEMODIALYSIS_SCHEDULE, bool>>> listVHisHemodialysisScheduleExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_HEMODIALYSIS_SCHEDULE, bool>>>();
    }
}
