using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisDrugUseAnalysis
{
    partial class HisDrugUseAnalysisCreate : BusinessBase
    {
		private List<HIS_DRUG_USE_ANALYSIS> recentHisDrugUseAnalysiss = new List<HIS_DRUG_USE_ANALYSIS>();
		
        internal HisDrugUseAnalysisCreate()
            : base()
        {

        }

        internal HisDrugUseAnalysisCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_DRUG_USE_ANALYSIS data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisDrugUseAnalysisCheck checker = new HisDrugUseAnalysisCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                valid = valid && checker.ExistsCode(data.DRUG_USE_ANALYSIS_CODE, null);
                if (valid)
                {
					if (!DAOWorker.HisDrugUseAnalysisDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisDrugUseAnalysis_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisDrugUseAnalysis that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisDrugUseAnalysiss.Add(data);
                    result = true;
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
		
		internal void RollbackData()
        {
            if (IsNotNullOrEmpty(this.recentHisDrugUseAnalysiss))
            {
                if (!DAOWorker.HisDrugUseAnalysisDAO.TruncateList(this.recentHisDrugUseAnalysiss))
                {
                    LogSystem.Warn("Rollback du lieu HisDrugUseAnalysis that bai, can kiem tra lai." + LogUtil.TraceData("recentHisDrugUseAnalysiss", this.recentHisDrugUseAnalysiss));
                }
				this.recentHisDrugUseAnalysiss = null;
            }
        }
    }
}
