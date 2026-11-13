using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisMimsInteractionLog
{
    partial class HisMimsInteractionLogCreate : BusinessBase
    {
		private List<HIS_MIMS_INTERACTION_LOG> recentHisMimsInteractionLogs = new List<HIS_MIMS_INTERACTION_LOG>();
		
        internal HisMimsInteractionLogCreate()
            : base()
        {

        }

        internal HisMimsInteractionLogCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_MIMS_INTERACTION_LOG data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisMimsInteractionLogCheck checker = new HisMimsInteractionLogCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisMimsInteractionLogDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisMimsInteractionLog_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisMimsInteractionLog that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisMimsInteractionLogs.Add(data);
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
		
		internal bool CreateList(List<HIS_MIMS_INTERACTION_LOG> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisMimsInteractionLogCheck checker = new HisMimsInteractionLogCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisMimsInteractionLogDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisMimsInteractionLog_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisMimsInteractionLog that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisMimsInteractionLogs.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisMimsInteractionLogs))
            {
                if (!DAOWorker.HisMimsInteractionLogDAO.TruncateList(this.recentHisMimsInteractionLogs))
                {
                    LogSystem.Warn("Rollback du lieu HisMimsInteractionLog that bai, can kiem tra lai." + LogUtil.TraceData("recentHisMimsInteractionLogs", this.recentHisMimsInteractionLogs));
                }
				this.recentHisMimsInteractionLogs = null;
            }
        }
    }
}
