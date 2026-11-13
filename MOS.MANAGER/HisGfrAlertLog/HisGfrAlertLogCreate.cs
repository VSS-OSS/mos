using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisGfrAlertLog
{
    partial class HisGfrAlertLogCreate : BusinessBase
    {
		private List<HIS_GFR_ALERT_LOG> recentHisGfrAlertLogs = new List<HIS_GFR_ALERT_LOG>();
		
        internal HisGfrAlertLogCreate()
            : base()
        {

        }

        internal HisGfrAlertLogCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_GFR_ALERT_LOG data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisGfrAlertLogCheck checker = new HisGfrAlertLogCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisGfrAlertLogDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisGfrAlertLog_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisGfrAlertLog that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisGfrAlertLogs.Add(data);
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
		
		internal bool CreateList(List<HIS_GFR_ALERT_LOG> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisGfrAlertLogCheck checker = new HisGfrAlertLogCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisGfrAlertLogDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisGfrAlertLog_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisGfrAlertLog that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisGfrAlertLogs.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisGfrAlertLogs))
            {
                if (!DAOWorker.HisGfrAlertLogDAO.TruncateList(this.recentHisGfrAlertLogs))
                {
                    LogSystem.Warn("Rollback du lieu HisGfrAlertLog that bai, can kiem tra lai." + LogUtil.TraceData("recentHisGfrAlertLogs", this.recentHisGfrAlertLogs));
                }
				this.recentHisGfrAlertLogs = null;
            }
        }
    }
}
