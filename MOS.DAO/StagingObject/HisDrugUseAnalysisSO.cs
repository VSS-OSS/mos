using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisDrugUseAnalysisSO : StagingObjectBase
    {
        public HisDrugUseAnalysisSO()
        {
            
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_DRUG_USE_ANALYSIS, bool>>> listHisDrugUseAnalysisExpression = new List<System.Linq.Expressions.Expression<Func<HIS_DRUG_USE_ANALYSIS, bool>>>();
    }
}
