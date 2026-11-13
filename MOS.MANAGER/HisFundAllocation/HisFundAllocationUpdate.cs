using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisFundAllocation
{
    partial class HisFundAllocationUpdate : BusinessBase
    {
		private List<HIS_FUND_ALLOCATION> beforeUpdateHisFundAllocations = new List<HIS_FUND_ALLOCATION>();
		
        internal HisFundAllocationUpdate()
            : base()
        {

        }

        internal HisFundAllocationUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_FUND_ALLOCATION data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisFundAllocationCheck checker = new HisFundAllocationCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_FUND_ALLOCATION raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {                    
					if (!DAOWorker.HisFundAllocationDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisFundAllocation_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisFundAllocation that bai." + LogUtil.TraceData("data", data));
                    }
					this.beforeUpdateHisFundAllocations.Add(raw);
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

        internal bool UpdateList(List<HIS_FUND_ALLOCATION> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisFundAllocationCheck checker = new HisFundAllocationCheck(param);
                List<HIS_FUND_ALLOCATION> listRaw = new List<HIS_FUND_ALLOCATION>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
					if (!DAOWorker.HisFundAllocationDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisFundAllocation_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisFundAllocation that bai." + LogUtil.TraceData("listData", listData));
                    }
					
					this.beforeUpdateHisFundAllocations.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisFundAllocations))
            {
                if (!DAOWorker.HisFundAllocationDAO.UpdateList(this.beforeUpdateHisFundAllocations))
                {
                    LogSystem.Warn("Rollback du lieu HisFundAllocation that bai, can kiem tra lai." + LogUtil.TraceData("HisFundAllocations", this.beforeUpdateHisFundAllocations));
                }
				this.beforeUpdateHisFundAllocations = null;
            }
        }
    }
}
