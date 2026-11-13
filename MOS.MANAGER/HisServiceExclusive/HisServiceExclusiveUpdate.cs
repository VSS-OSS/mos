using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisServiceExclusive
{
    partial class HisServiceExclusiveUpdate : BusinessBase
    {
		private List<HIS_SERVICE_EXCLUSIVE> beforeUpdateHisServiceExclusives = new List<HIS_SERVICE_EXCLUSIVE>();
		
        internal HisServiceExclusiveUpdate()
            : base()
        {

        }

        internal HisServiceExclusiveUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_SERVICE_EXCLUSIVE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisServiceExclusiveCheck checker = new HisServiceExclusiveCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_SERVICE_EXCLUSIVE raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.VerifyExclusivePair(data);
                if (valid)
                {                    
					if (!DAOWorker.HisServiceExclusiveDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisServiceExclusive_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisServiceExclusive that bai." + LogUtil.TraceData("data", data));
                    }
					this.beforeUpdateHisServiceExclusives.Add(raw);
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

        internal bool UpdateList(List<HIS_SERVICE_EXCLUSIVE> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisServiceExclusiveCheck checker = new HisServiceExclusiveCheck(param);
                List<HIS_SERVICE_EXCLUSIVE> listRaw = new List<HIS_SERVICE_EXCLUSIVE>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                valid = valid && checker.VerifyExclusivePairs(listData);
                if (valid)
                {
					if (!DAOWorker.HisServiceExclusiveDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisServiceExclusive_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisServiceExclusive that bai." + LogUtil.TraceData("listData", listData));
                    }
					
					this.beforeUpdateHisServiceExclusives.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisServiceExclusives))
            {
                if (!DAOWorker.HisServiceExclusiveDAO.UpdateList(this.beforeUpdateHisServiceExclusives))
                {
                    LogSystem.Warn("Rollback du lieu HisServiceExclusive that bai, can kiem tra lai." + LogUtil.TraceData("HisServiceExclusives", this.beforeUpdateHisServiceExclusives));
                }
				this.beforeUpdateHisServiceExclusives = null;
            }
        }
    }
}
