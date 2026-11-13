using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisProcessingLockSO : StagingObjectBase
    {
        public HisProcessingLockSO()
        {
            
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_PROCESSING_LOCK, bool>>> listHisProcessingLockExpression = new List<System.Linq.Expressions.Expression<Func<HIS_PROCESSING_LOCK, bool>>>();
    }
}
