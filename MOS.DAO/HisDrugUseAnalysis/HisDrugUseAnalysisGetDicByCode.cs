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
        public Dictionary<string, HIS_DRUG_USE_ANALYSIS> GetDicByCode(HisDrugUseAnalysisSO search, CommonParam param)
        {
            Dictionary<string, HIS_DRUG_USE_ANALYSIS> dic = new Dictionary<string, HIS_DRUG_USE_ANALYSIS>();
            try
            {
                List<HIS_DRUG_USE_ANALYSIS> listRecord = Get(search, param);
                if (listRecord != null)
                {
                    foreach (var item in listRecord)
                    {
                        if (!dic.ContainsKey(item.DRUG_USE_ANALYSIS_CODE))
                        {
                            dic.Add(item.DRUG_USE_ANALYSIS_CODE, item);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logging(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => search), search) + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => param), param), LogType.Error);
                LogSystem.Error(ex);
                dic.Clear();
            }
            return dic;
        }
    }
}
