using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisHemodialysisSchedule
{
    partial class HisHemodialysisScheduleUpdate : BusinessBase
    {
		private List<HIS_HEMODIALYSIS_SCHEDULE> beforeUpdateHisHemodialysisSchedules = new List<HIS_HEMODIALYSIS_SCHEDULE>();
		
        internal HisHemodialysisScheduleUpdate()
            : base()
        {

        }

        internal HisHemodialysisScheduleUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_HEMODIALYSIS_SCHEDULE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisHemodialysisScheduleCheck checker = new HisHemodialysisScheduleCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_HEMODIALYSIS_SCHEDULE raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.HEMODIALYSIS_SCHEDULE_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisHemodialysisScheduleDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisHemodialysisSchedule_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisHemodialysisSchedule that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisHemodialysisSchedules.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_HEMODIALYSIS_SCHEDULE> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisHemodialysisScheduleCheck checker = new HisHemodialysisScheduleCheck(param);
                List<HIS_HEMODIALYSIS_SCHEDULE> listRaw = new List<HIS_HEMODIALYSIS_SCHEDULE>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.HEMODIALYSIS_SCHEDULE_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisHemodialysisScheduleDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisHemodialysisSchedule_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisHemodialysisSchedule that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisHemodialysisSchedules.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisHemodialysisSchedules))
            {
                if (!DAOWorker.HisHemodialysisScheduleDAO.UpdateList(this.beforeUpdateHisHemodialysisSchedules))
                {
                    LogSystem.Warn("Rollback du lieu HisHemodialysisSchedule that bai, can kiem tra lai." + LogUtil.TraceData("HisHemodialysisSchedules", this.beforeUpdateHisHemodialysisSchedules));
                }
				this.beforeUpdateHisHemodialysisSchedules = null;
            }
        }
    }
}
