using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisServiceSpecialitySO : StagingObjectBase
    {
        public HisServiceSpecialitySO()
        {

        }

        public List<System.Linq.Expressions.Expression<Func<HIS_SERVICE_SPECIALITY, bool>>> listHisServiceSpecialityExpression = new List<System.Linq.Expressions.Expression<Func<HIS_SERVICE_SPECIALITY, bool>>>();
    }
}
