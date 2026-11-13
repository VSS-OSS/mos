using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisSurgQuotaSO : StagingObjectBase
    {
        public HisSurgQuotaSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_SURG_QUOTA, bool>>> listHisSurgQuotaExpression = new List<System.Linq.Expressions.Expression<Func<HIS_SURG_QUOTA, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_SURG_QUOTA, bool>>> listVHisSurgQuotaExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_SURG_QUOTA, bool>>>();
    }
}
