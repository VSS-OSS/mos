using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisMimsMappingSO : StagingObjectBase
    {
        public HisMimsMappingSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_MIMS_MAPPING, bool>>> listHisMimsMappingExpression = new List<System.Linq.Expressions.Expression<Func<HIS_MIMS_MAPPING, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_MIMS_MAPPING, bool>>> listVHisMimsMappingExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_MIMS_MAPPING, bool>>>();
    }
}
