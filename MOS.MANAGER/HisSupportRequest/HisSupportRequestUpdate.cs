using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisSupportRequest
{
    partial class HisSupportRequestUpdate : BusinessBase
    {
		private List<HIS_SUPPORT_REQUEST> beforeUpdateHisSupportRequests = new List<HIS_SUPPORT_REQUEST>();
		
        internal HisSupportRequestUpdate()
            : base()
        {

        }

        internal HisSupportRequestUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_SUPPORT_REQUEST data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisSupportRequestCheck checker = new HisSupportRequestCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_SUPPORT_REQUEST raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {                    
					if (!DAOWorker.HisSupportRequestDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSupportRequest_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisSupportRequest that bai." + LogUtil.TraceData("data", data));
                    }
					this.beforeUpdateHisSupportRequests.Add(raw);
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

        internal bool UpdateList(List<HIS_SUPPORT_REQUEST> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisSupportRequestCheck checker = new HisSupportRequestCheck(param);
                List<HIS_SUPPORT_REQUEST> listRaw = new List<HIS_SUPPORT_REQUEST>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
					if (!DAOWorker.HisSupportRequestDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSupportRequest_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisSupportRequest that bai." + LogUtil.TraceData("listData", listData));
                    }
					
					this.beforeUpdateHisSupportRequests.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisSupportRequests))
            {
                if (!DAOWorker.HisSupportRequestDAO.UpdateList(this.beforeUpdateHisSupportRequests))
                {
                    LogSystem.Warn("Rollback du lieu HisSupportRequest that bai, can kiem tra lai." + LogUtil.TraceData("HisSupportRequests", this.beforeUpdateHisSupportRequests));
                }
				this.beforeUpdateHisSupportRequests = null;
            }
        }
    }
}
