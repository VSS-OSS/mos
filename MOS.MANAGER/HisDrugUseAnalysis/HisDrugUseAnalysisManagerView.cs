using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisDrugUseAnalysis
{
    public partial class HisDrugUseAnalysisManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_DRUG_USE_ANALYSIS>> GetView(HisDrugUseAnalysisViewFilterQuery filter)
        {
            ApiResultObject<List<V_HIS_DRUG_USE_ANALYSIS>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_DRUG_USE_ANALYSIS> resultData = null;
                if (valid)
                {
                    resultData = new HisDrugUseAnalysisGet(param).GetView(filter);
                }
                result = this.PackSuccess(resultData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }
            return result;
        }
    }
}
