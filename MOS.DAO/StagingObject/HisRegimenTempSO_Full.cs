using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisRegimenTempSO : StagingObjectBase
    {
        public HisRegimenTempSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_REGIMEN_TEMP, bool>>> listHisRegimenTempExpression = new List<System.Linq.Expressions.Expression<Func<HIS_REGIMEN_TEMP, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_REGIMEN_TEMP, bool>>> listVHisRegimenTempExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_REGIMEN_TEMP, bool>>>();
    }
}
