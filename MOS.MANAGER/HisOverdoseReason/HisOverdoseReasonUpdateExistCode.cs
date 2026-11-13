using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisOverdoseReason
{
    partial class HisOverdoseReasonUpdate : BusinessBase
    {
		private List<HIS_OVERDOSE_REASON> beforeUpdateHisOverdoseReasons = new List<HIS_OVERDOSE_REASON>();
		
        internal HisOverdoseReasonUpdate()
            : base()
        {

        }

        internal HisOverdoseReasonUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_OVERDOSE_REASON data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisOverdoseReasonCheck checker = new HisOverdoseReasonCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_OVERDOSE_REASON raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.OVERDOSE_REASON_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisOverdoseReasonDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisOverdoseReason_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisOverdoseReason that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisOverdoseReasons.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_OVERDOSE_REASON> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisOverdoseReasonCheck checker = new HisOverdoseReasonCheck(param);
                List<HIS_OVERDOSE_REASON> listRaw = new List<HIS_OVERDOSE_REASON>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.OVERDOSE_REASON_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisOverdoseReasonDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisOverdoseReason_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisOverdoseReason that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisOverdoseReasons.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisOverdoseReasons))
            {
                if (!DAOWorker.HisOverdoseReasonDAO.UpdateList(this.beforeUpdateHisOverdoseReasons))
                {
                    LogSystem.Warn("Rollback du lieu HisOverdoseReason that bai, can kiem tra lai." + LogUtil.TraceData("HisOverdoseReasons", this.beforeUpdateHisOverdoseReasons));
                }
				this.beforeUpdateHisOverdoseReasons = null;
            }
        }
    }
}
