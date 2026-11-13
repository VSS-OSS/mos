using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisIcdSkinPathologySO : StagingObjectBase
    {
        public HisIcdSkinPathologySO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_ICD_SKIN_PATHOLOGY, bool>>> listHisIcdSkinPathologyExpression = new List<System.Linq.Expressions.Expression<Func<HIS_ICD_SKIN_PATHOLOGY, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_ICD_SKIN_PATHOLOGY, bool>>> listVHisIcdSkinPathologyExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_ICD_SKIN_PATHOLOGY, bool>>>();
    }
}
