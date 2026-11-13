using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisKskSytHcmSO : StagingObjectBase
    {
        public HisKskSytHcmSO()
        {
            
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_KSK_SYT_HCM, bool>>> listHisKskSytHcmExpression = new List<System.Linq.Expressions.Expression<Func<HIS_KSK_SYT_HCM, bool>>>();
    }
}
