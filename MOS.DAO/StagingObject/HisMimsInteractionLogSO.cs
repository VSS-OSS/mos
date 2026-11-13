using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisMimsInteractionLogSO : StagingObjectBase
    {
        public HisMimsInteractionLogSO()
        {
            
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_MIMS_INTERACTION_LOG, bool>>> listHisMimsInteractionLogExpression = new List<System.Linq.Expressions.Expression<Func<HIS_MIMS_INTERACTION_LOG, bool>>>();
    }
}
