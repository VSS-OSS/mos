using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisSereServViexSO : StagingObjectBase
    {
        public HisSereServViexSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_SERE_SERV_VIEX, bool>>> listHisSereServViexExpression = new List<System.Linq.Expressions.Expression<Func<HIS_SERE_SERV_VIEX, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_SERE_SERV_VIEX, bool>>> listVHisSereServViexExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_SERE_SERV_VIEX, bool>>>();
    }
}
