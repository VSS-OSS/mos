using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisSurgQuotaDetailSO : StagingObjectBase
    {
        public HisSurgQuotaDetailSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_SURG_QUOTA_DETAIL, bool>>> listHisSurgQuotaDetailExpression = new List<System.Linq.Expressions.Expression<Func<HIS_SURG_QUOTA_DETAIL, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_SURG_QUOTA_DETAIL, bool>>> listVHisSurgQuotaDetailExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_SURG_QUOTA_DETAIL, bool>>>();
    }
}
