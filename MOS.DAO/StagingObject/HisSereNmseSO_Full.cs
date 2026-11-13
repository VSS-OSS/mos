using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisSereNmseSO : StagingObjectBase
    {
        public HisSereNmseSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_SERE_NMSE, bool>>> listHisSereNmseExpression = new List<System.Linq.Expressions.Expression<Func<HIS_SERE_NMSE, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_SERE_NMSE, bool>>> listVHisSereNmseExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_SERE_NMSE, bool>>>();
    }
}
