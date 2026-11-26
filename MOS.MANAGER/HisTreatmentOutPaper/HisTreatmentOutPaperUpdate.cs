using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisTreatmentOutPaper
{
    partial class HisTreatmentOutPaperUpdate : BusinessBase
    {
		private List<HIS_TREATMENT_OUT_PAPER> beforeUpdateHisTreatmentOutPapers = new List<HIS_TREATMENT_OUT_PAPER>();
		
        internal HisTreatmentOutPaperUpdate()
            : base()
        {

        }

        internal HisTreatmentOutPaperUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_TREATMENT_OUT_PAPER data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisTreatmentOutPaperCheck checker = new HisTreatmentOutPaperCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_TREATMENT_OUT_PAPER raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {                    
					if (!DAOWorker.HisTreatmentOutPaperDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisTreatmentOutPaper_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisTreatmentOutPaper that bai." + LogUtil.TraceData("data", data));
                    }
					this.beforeUpdateHisTreatmentOutPapers.Add(raw);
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

        internal bool UpdateList(List<HIS_TREATMENT_OUT_PAPER> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisTreatmentOutPaperCheck checker = new HisTreatmentOutPaperCheck(param);
                List<HIS_TREATMENT_OUT_PAPER> listRaw = new List<HIS_TREATMENT_OUT_PAPER>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
					if (!DAOWorker.HisTreatmentOutPaperDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisTreatmentOutPaper_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisTreatmentOutPaper that bai." + LogUtil.TraceData("listData", listData));
                    }
					
					this.beforeUpdateHisTreatmentOutPapers.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisTreatmentOutPapers))
            {
                if (!DAOWorker.HisTreatmentOutPaperDAO.UpdateList(this.beforeUpdateHisTreatmentOutPapers))
                {
                    LogSystem.Warn("Rollback du lieu HisTreatmentOutPaper that bai, can kiem tra lai." + LogUtil.TraceData("HisTreatmentOutPapers", this.beforeUpdateHisTreatmentOutPapers));
                }
				this.beforeUpdateHisTreatmentOutPapers = null;
            }
        }
    }
}
