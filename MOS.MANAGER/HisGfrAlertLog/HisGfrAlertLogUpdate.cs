using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisGfrAlertLog
{
    partial class HisGfrAlertLogUpdate : BusinessBase
    {
		private List<HIS_GFR_ALERT_LOG> beforeUpdateHisGfrAlertLogs = new List<HIS_GFR_ALERT_LOG>();
		
        internal HisGfrAlertLogUpdate()
            : base()
        {

        }

        internal HisGfrAlertLogUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_GFR_ALERT_LOG data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisGfrAlertLogCheck checker = new HisGfrAlertLogCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_GFR_ALERT_LOG raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {                    
					if (!DAOWorker.HisGfrAlertLogDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisGfrAlertLog_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisGfrAlertLog that bai." + LogUtil.TraceData("data", data));
                    }
					this.beforeUpdateHisGfrAlertLogs.Add(raw);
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

        internal bool UpdateList(List<HIS_GFR_ALERT_LOG> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisGfrAlertLogCheck checker = new HisGfrAlertLogCheck(param);
                List<HIS_GFR_ALERT_LOG> listRaw = new List<HIS_GFR_ALERT_LOG>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
					if (!DAOWorker.HisGfrAlertLogDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisGfrAlertLog_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisGfrAlertLog that bai." + LogUtil.TraceData("listData", listData));
                    }
					
					this.beforeUpdateHisGfrAlertLogs.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisGfrAlertLogs))
            {
                if (!DAOWorker.HisGfrAlertLogDAO.UpdateList(this.beforeUpdateHisGfrAlertLogs))
                {
                    LogSystem.Warn("Rollback du lieu HisGfrAlertLog that bai, can kiem tra lai." + LogUtil.TraceData("HisGfrAlertLogs", this.beforeUpdateHisGfrAlertLogs));
                }
				this.beforeUpdateHisGfrAlertLogs = null;
            }
        }
    }
}
