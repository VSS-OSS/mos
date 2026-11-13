using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisReceivingReport
{
    partial class HisReceivingReportCreate : BusinessBase
    {
		private List<HIS_RECEIVING_REPORT> recentHisReceivingReports = new List<HIS_RECEIVING_REPORT>();
		
        internal HisReceivingReportCreate()
            : base()
        {

        }

        internal HisReceivingReportCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_RECEIVING_REPORT data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisReceivingReportCheck checker = new HisReceivingReportCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                valid = valid && checker.ExistsCode(data.RECEIVING_REPORT_CODE, null);
                if (valid)
                {
					if (!DAOWorker.HisReceivingReportDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisReceivingReport_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisReceivingReport that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisReceivingReports.Add(data);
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
            if (IsNotNullOrEmpty(this.recentHisReceivingReports))
            {
                if (!DAOWorker.HisReceivingReportDAO.TruncateList(this.recentHisReceivingReports))
                {
                    LogSystem.Warn("Rollback du lieu HisReceivingReport that bai, can kiem tra lai." + LogUtil.TraceData("recentHisReceivingReports", this.recentHisReceivingReports));
                }
				this.recentHisReceivingReports = null;
            }
        }
    }
}
