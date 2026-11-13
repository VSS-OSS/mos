using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisMimsAllergyMappingSO : StagingObjectBase
    {
        public HisMimsAllergyMappingSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_MIMS_ALLERGY_MAPPING, bool>>> listHisMimsAllergyMappingExpression = new List<System.Linq.Expressions.Expression<Func<HIS_MIMS_ALLERGY_MAPPING, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_MIMS_ALLERGY_MAPPING, bool>>> listVHisMimsAllergyMappingExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_MIMS_ALLERGY_MAPPING, bool>>>();
    }
}
