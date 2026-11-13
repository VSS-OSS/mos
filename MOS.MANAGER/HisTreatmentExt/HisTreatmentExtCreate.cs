using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTreatmentExt
{
    partial class HisTreatmentExtCreate : BusinessBase
    {
		private List<HIS_TREATMENT_EXT> recentHisTreatmentExts = new List<HIS_TREATMENT_EXT>();
		
        internal HisTreatmentExtCreate()
            : base()
        {

        }

        internal HisTreatmentExtCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_TREATMENT_EXT data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisTreatmentExtCheck checker = new HisTreatmentExtCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisTreatmentExtDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisTreatmentExt_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisTreatmentExt that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisTreatmentExts.Add(data);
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
		
		internal bool CreateList(List<HIS_TREATMENT_EXT> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisTreatmentExtCheck checker = new HisTreatmentExtCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisTreatmentExtDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisTreatmentExt_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisTreatmentExt that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisTreatmentExts.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisTreatmentExts))
            {
                if (!DAOWorker.HisTreatmentExtDAO.TruncateList(this.recentHisTreatmentExts))
                {
                    LogSystem.Warn("Rollback du lieu HisTreatmentExt that bai, can kiem tra lai." + LogUtil.TraceData("recentHisTreatmentExts", this.recentHisTreatmentExts));
                }
				this.recentHisTreatmentExts = null;
            }
        }
    }
}
