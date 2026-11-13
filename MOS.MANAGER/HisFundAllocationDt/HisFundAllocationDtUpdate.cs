using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisFundAllocationDt
{
    partial class HisFundAllocationDtUpdate : BusinessBase
    {
		private List<HIS_FUND_ALLOCATION_DT> beforeUpdateHisFundAllocationDts = new List<HIS_FUND_ALLOCATION_DT>();
		
        internal HisFundAllocationDtUpdate()
            : base()
        {

        }

        internal HisFundAllocationDtUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_FUND_ALLOCATION_DT data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisFundAllocationDtCheck checker = new HisFundAllocationDtCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_FUND_ALLOCATION_DT raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {                    
					if (!DAOWorker.HisFundAllocationDtDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisFundAllocationDt_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisFundAllocationDt that bai." + LogUtil.TraceData("data", data));
                    }
					this.beforeUpdateHisFundAllocationDts.Add(raw);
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

        internal bool UpdateList(List<HIS_FUND_ALLOCATION_DT> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisFundAllocationDtCheck checker = new HisFundAllocationDtCheck(param);
                List<HIS_FUND_ALLOCATION_DT> listRaw = new List<HIS_FUND_ALLOCATION_DT>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
					if (!DAOWorker.HisFundAllocationDtDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisFundAllocationDt_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisFundAllocationDt that bai." + LogUtil.TraceData("listData", listData));
                    }
					
					this.beforeUpdateHisFundAllocationDts.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisFundAllocationDts))
            {
                if (!DAOWorker.HisFundAllocationDtDAO.UpdateList(this.beforeUpdateHisFundAllocationDts))
                {
                    LogSystem.Warn("Rollback du lieu HisFundAllocationDt that bai, can kiem tra lai." + LogUtil.TraceData("HisFundAllocationDts", this.beforeUpdateHisFundAllocationDts));
                }
				this.beforeUpdateHisFundAllocationDts = null;
            }
        }
    }
}
