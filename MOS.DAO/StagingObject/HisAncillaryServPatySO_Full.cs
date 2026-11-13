using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisAncillaryServPatySO : StagingObjectBase
    {
        public HisAncillaryServPatySO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_ANCILLARY_SERV_PATY, bool>>> listHisAncillaryServPatyExpression = new List<System.Linq.Expressions.Expression<Func<HIS_ANCILLARY_SERV_PATY, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_ANCILLARY_SERV_PATY, bool>>> listVHisAncillaryServPatyExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_ANCILLARY_SERV_PATY, bool>>>();
    }
}
