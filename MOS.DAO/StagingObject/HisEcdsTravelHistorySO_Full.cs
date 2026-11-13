using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisEcdsTravelHistorySO : StagingObjectBase
    {
        public HisEcdsTravelHistorySO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_ECDS_TRAVEL_HISTORY, bool>>> listHisEcdsTravelHistoryExpression = new List<System.Linq.Expressions.Expression<Func<HIS_ECDS_TRAVEL_HISTORY, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_ECDS_TRAVEL_HISTORY, bool>>> listVHisEcdsTravelHistoryExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_ECDS_TRAVEL_HISTORY, bool>>>();
    }
}
