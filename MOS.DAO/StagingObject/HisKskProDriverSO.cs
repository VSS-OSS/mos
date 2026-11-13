using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisKskProDriverSO : StagingObjectBase
    {
        public HisKskProDriverSO()
        {
            
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_KSK_PRO_DRIVER, bool>>> listHisKskProDriverExpression = new List<System.Linq.Expressions.Expression<Func<HIS_KSK_PRO_DRIVER, bool>>>();
    }
}
