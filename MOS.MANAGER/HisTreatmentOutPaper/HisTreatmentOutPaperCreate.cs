using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTreatmentOutPaper
{
    partial class HisTreatmentOutPaperCreate : BusinessBase
    {
		private List<HIS_TREATMENT_OUT_PAPER> recentHisTreatmentOutPapers = new List<HIS_TREATMENT_OUT_PAPER>();
		
        internal HisTreatmentOutPaperCreate()
            : base()
        {

        }

        internal HisTreatmentOutPaperCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_TREATMENT_OUT_PAPER data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisTreatmentOutPaperCheck checker = new HisTreatmentOutPaperCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisTreatmentOutPaperDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisTreatmentOutPaper_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisTreatmentOutPaper that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisTreatmentOutPapers.Add(data);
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
		
		internal bool CreateList(List<HIS_TREATMENT_OUT_PAPER> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisTreatmentOutPaperCheck checker = new HisTreatmentOutPaperCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisTreatmentOutPaperDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisTreatmentOutPaper_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisTreatmentOutPaper that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisTreatmentOutPapers.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisTreatmentOutPapers))
            {
                if (!DAOWorker.HisTreatmentOutPaperDAO.TruncateList(this.recentHisTreatmentOutPapers))
                {
                    LogSystem.Warn("Rollback du lieu HisTreatmentOutPaper that bai, can kiem tra lai." + LogUtil.TraceData("recentHisTreatmentOutPapers", this.recentHisTreatmentOutPapers));
                }
				this.recentHisTreatmentOutPapers = null;
            }
        }
    }
}
