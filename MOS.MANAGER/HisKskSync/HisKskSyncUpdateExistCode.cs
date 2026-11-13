using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisKskSync
{
    partial class HisKskSyncUpdate : BusinessBase
    {
		private List<HIS_KSK_SYNC> beforeUpdateHisKskSyncs = new List<HIS_KSK_SYNC>();
		
        internal HisKskSyncUpdate()
            : base()
        {

        }

        internal HisKskSyncUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_KSK_SYNC data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisKskSyncCheck checker = new HisKskSyncCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_KSK_SYNC raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.KSK_SYNC_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisKskSyncDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisKskSync_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisKskSync that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisKskSyncs.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_KSK_SYNC> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisKskSyncCheck checker = new HisKskSyncCheck(param);
                List<HIS_KSK_SYNC> listRaw = new List<HIS_KSK_SYNC>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.KSK_SYNC_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisKskSyncDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisKskSync_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisKskSync that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisKskSyncs.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisKskSyncs))
            {
                if (!DAOWorker.HisKskSyncDAO.UpdateList(this.beforeUpdateHisKskSyncs))
                {
                    LogSystem.Warn("Rollback du lieu HisKskSync that bai, can kiem tra lai." + LogUtil.TraceData("HisKskSyncs", this.beforeUpdateHisKskSyncs));
                }
				this.beforeUpdateHisKskSyncs = null;
            }
        }
    }
}
