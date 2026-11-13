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
        internal V_HIS_DRUG_USE_ANALYSIS GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisDrugUseAnalysisViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_DRUG_USE_ANALYSIS GetViewByCode(string code, HisDrugUseAnalysisViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisDrugUseAnalysisDAO.GetViewByCode(code, filter.Query());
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
