using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisDrugUseAnalysis
{
    partial class HisDrugUseAnalysisGet : BusinessBase
    {
        internal List<V_HIS_DRUG_USE_ANALYSIS> GetView(HisDrugUseAnalysisViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisDrugUseAnalysisDAO.GetView(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }
    }
}
