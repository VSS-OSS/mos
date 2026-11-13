using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisDrugUseAnalysis
{
    partial class HisDrugUseAnalysisUpdate : BusinessBase
    {
		private List<HIS_DRUG_USE_ANALYSIS> beforeUpdateHisDrugUseAnalysiss = new List<HIS_DRUG_USE_ANALYSIS>();
		
        internal HisDrugUseAnalysisUpdate()
            : base()
        {

        }

        internal HisDrugUseAnalysisUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_DRUG_USE_ANALYSIS data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisDrugUseAnalysisCheck checker = new HisDrugUseAnalysisCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_DRUG_USE_ANALYSIS raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.DRUG_USE_ANALYSIS_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisDrugUseAnalysisDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisDrugUseAnalysis_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisDrugUseAnalysis that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisDrugUseAnalysiss.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_DRUG_USE_ANALYSIS> listData)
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
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.DRUG_USE_ANALYSIS_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisDrugUseAnalysisDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisDrugUseAnalysis_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisDrugUseAnalysis that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisDrugUseAnalysiss.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisDrugUseAnalysiss))
            {
                if (!DAOWorker.HisDrugUseAnalysisDAO.UpdateList(this.beforeUpdateHisDrugUseAnalysiss))
                {
                    LogSystem.Warn("Rollback du lieu HisDrugUseAnalysis that bai, can kiem tra lai." + LogUtil.TraceData("HisDrugUseAnalysiss", this.beforeUpdateHisDrugUseAnalysiss));
                }
				this.beforeUpdateHisDrugUseAnalysiss = null;
            }
        }
    }
}
