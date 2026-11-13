using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisMimsInteractionLog
{
    partial class HisMimsInteractionLogUpdate : BusinessBase
    {
		private List<HIS_MIMS_INTERACTION_LOG> beforeUpdateHisMimsInteractionLogs = new List<HIS_MIMS_INTERACTION_LOG>();
		
        internal HisMimsInteractionLogUpdate()
            : base()
        {

        }

        internal HisMimsInteractionLogUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_MIMS_INTERACTION_LOG data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisMimsInteractionLogCheck checker = new HisMimsInteractionLogCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_MIMS_INTERACTION_LOG raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.MIMS_INTERACTION_LOG_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisMimsInteractionLogDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisMimsInteractionLog_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisMimsInteractionLog that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisMimsInteractionLogs.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_MIMS_INTERACTION_LOG> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisMimsInteractionLogCheck checker = new HisMimsInteractionLogCheck(param);
                List<HIS_MIMS_INTERACTION_LOG> listRaw = new List<HIS_MIMS_INTERACTION_LOG>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.MIMS_INTERACTION_LOG_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisMimsInteractionLogDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisMimsInteractionLog_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisMimsInteractionLog that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisMimsInteractionLogs.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisMimsInteractionLogs))
            {
                if (!DAOWorker.HisMimsInteractionLogDAO.UpdateList(this.beforeUpdateHisMimsInteractionLogs))
                {
                    LogSystem.Warn("Rollback du lieu HisMimsInteractionLog that bai, can kiem tra lai." + LogUtil.TraceData("HisMimsInteractionLogs", this.beforeUpdateHisMimsInteractionLogs));
                }
				this.beforeUpdateHisMimsInteractionLogs = null;
            }
        }
    }
}
