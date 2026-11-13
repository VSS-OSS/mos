using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisHealthVaccinationSO : StagingObjectBase
    {
        public HisHealthVaccinationSO()
        {

        }

        public List<System.Linq.Expressions.Expression<Func<HIS_HEALTH_VACCINATION, bool>>> listHisHealthVaccinationExpression = new List<System.Linq.Expressions.Expression<Func<HIS_HEALTH_VACCINATION, bool>>>();
    }
}
