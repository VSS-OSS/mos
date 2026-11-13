using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisKskMentalSO : StagingObjectBase
    {
        public HisKskMentalSO()
        {
            
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_KSK_MENTAL, bool>>> listHisKskMentalExpression = new List<System.Linq.Expressions.Expression<Func<HIS_KSK_MENTAL, bool>>>();
    }
}
