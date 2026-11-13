using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisReceivingReport
{
    partial class HisReceivingReportUpdate : BusinessBase
    {
		private List<HIS_RECEIVING_REPORT> beforeUpdateHisReceivingReports = new List<HIS_RECEIVING_REPORT>();
		
        internal HisReceivingReportUpdate()
            : base()
        {

        }

        internal HisReceivingReportUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_RECEIVING_REPORT data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisReceivingReportCheck checker = new HisReceivingReportCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_RECEIVING_REPORT raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.RECEIVING_REPORT_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisReceivingReportDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisReceivingReport_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisReceivingReport that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisReceivingReports.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_RECEIVING_REPORT> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisReceivingReportCheck checker = new HisReceivingReportCheck(param);
                List<HIS_RECEIVING_REPORT> listRaw = new List<HIS_RECEIVING_REPORT>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.RECEIVING_REPORT_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisReceivingReportDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisReceivingReport_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisReceivingReport that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisReceivingReports.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisReceivingReports))
            {
                if (!DAOWorker.HisReceivingReportDAO.UpdateList(this.beforeUpdateHisReceivingReports))
                {
                    LogSystem.Warn("Rollback du lieu HisReceivingReport that bai, can kiem tra lai." + LogUtil.TraceData("HisReceivingReports", this.beforeUpdateHisReceivingReports));
                }
				this.beforeUpdateHisReceivingReports = null;
            }
        }
    }
}
