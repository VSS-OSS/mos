using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisHemodialysisSchedule
{
    partial class HisHemodialysisScheduleCreate : BusinessBase
    {
		private List<HIS_HEMODIALYSIS_SCHEDULE> recentHisHemodialysisSchedules = new List<HIS_HEMODIALYSIS_SCHEDULE>();
		
        internal HisHemodialysisScheduleCreate()
            : base()
        {

        }

        internal HisHemodialysisScheduleCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_HEMODIALYSIS_SCHEDULE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisHemodialysisScheduleCheck checker = new HisHemodialysisScheduleCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisHemodialysisScheduleDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisHemodialysisSchedule_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisHemodialysisSchedule that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisHemodialysisSchedules.Add(data);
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
		
		internal bool CreateList(List<HIS_HEMODIALYSIS_SCHEDULE> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisHemodialysisScheduleCheck checker = new HisHemodialysisScheduleCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisHemodialysisScheduleDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisHemodialysisSchedule_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisHemodialysisSchedule that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisHemodialysisSchedules.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisHemodialysisSchedules))
            {
                if (!DAOWorker.HisHemodialysisScheduleDAO.TruncateList(this.recentHisHemodialysisSchedules))
                {
                    LogSystem.Warn("Rollback du lieu HisHemodialysisSchedule that bai, can kiem tra lai." + LogUtil.TraceData("recentHisHemodialysisSchedules", this.recentHisHemodialysisSchedules));
                }
				this.recentHisHemodialysisSchedules = null;
            }
        }
    }
}
