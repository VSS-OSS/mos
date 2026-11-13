using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisDrugUseAnalysis
{
    partial class HisDrugUseAnalysisDelete : BusinessBase
    {
        internal HisDrugUseAnalysisDelete()
            : base()
        {

        }

        internal HisDrugUseAnalysisDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_DRUG_USE_ANALYSIS data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisDrugUseAnalysisCheck checker = new HisDrugUseAnalysisCheck(param);
                valid = valid && IsNotNull(data);
                HIS_DRUG_USE_ANALYSIS raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisDrugUseAnalysisDAO.Delete(data);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        internal bool DeleteList(List<HIS_DRUG_USE_ANALYSIS> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisDrugUseAnalysisCheck checker = new HisDrugUseAnalysisCheck(param);
                List<HIS_DRUG_USE_ANALYSIS> listRaw = new List<HIS_DRUG_USE_ANALYSIS>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisDrugUseAnalysisDAO.DeleteList(listData);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }
    }
}
