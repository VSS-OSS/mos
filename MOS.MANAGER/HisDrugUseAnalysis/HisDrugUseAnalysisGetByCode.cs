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
        internal HIS_DRUG_USE_ANALYSIS GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisDrugUseAnalysisFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_DRUG_USE_ANALYSIS GetByCode(string code, HisDrugUseAnalysisFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisDrugUseAnalysisDAO.GetByCode(code, filter.Query());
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
