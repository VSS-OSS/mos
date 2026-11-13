using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisDrugUseAnalysis
{
    partial class HisDrugUseAnalysisGet : EntityBase
    {
        public V_HIS_DRUG_USE_ANALYSIS GetViewByCode(string code, HisDrugUseAnalysisSO search)
        {
            V_HIS_DRUG_USE_ANALYSIS result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNullOrEmpty(code);
                if (valid)
                {
                    using (var ctx = new AppContextView())
                    {
                        var query = ctx.V_HIS_DRUG_USE_ANALYSIS.AsQueryable().Where(p => p.DRUG_USE_ANALYSIS_CODE == code);
                        if (search.listVHisDrugUseAnalysisExpression != null && search.listVHisDrugUseAnalysisExpression.Count > 0)
                        {
                            foreach (var item in search.listVHisDrugUseAnalysisExpression)
                            {
                                query = query.Where(item);
                            }
                        }
                        result = query.SingleOrDefault();
                    }
                }
            }
            catch (Exception ex)
            {
                Logging(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => code), code) + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => search), search), LogType.Error);
                LogSystem.Error(ex);
                result = null;
            }
            return result;
        }
    }
}
