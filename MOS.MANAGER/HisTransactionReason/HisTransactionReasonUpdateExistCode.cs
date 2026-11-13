using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisTransactionReason
{
    partial class HisTransactionReasonUpdate : BusinessBase
    {
		private List<HIS_TRANSACTION_REASON> beforeUpdateHisTransactionReasons = new List<HIS_TRANSACTION_REASON>();
		
        internal HisTransactionReasonUpdate()
            : base()
        {

        }

        internal HisTransactionReasonUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_TRANSACTION_REASON data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisTransactionReasonCheck checker = new HisTransactionReasonCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_TRANSACTION_REASON raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.TRANSACTION_REASON_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisTransactionReasonDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisTransactionReason_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisTransactionReason that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisTransactionReasons.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_TRANSACTION_REASON> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisTransactionReasonCheck checker = new HisTransactionReasonCheck(param);
                List<HIS_TRANSACTION_REASON> listRaw = new List<HIS_TRANSACTION_REASON>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.TRANSACTION_REASON_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisTransactionReasonDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisTransactionReason_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisTransactionReason that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisTransactionReasons.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisTransactionReasons))
            {
                if (!DAOWorker.HisTransactionReasonDAO.UpdateList(this.beforeUpdateHisTransactionReasons))
                {
                    LogSystem.Warn("Rollback du lieu HisTransactionReason that bai, can kiem tra lai." + LogUtil.TraceData("HisTransactionReasons", this.beforeUpdateHisTransactionReasons));
                }
				this.beforeUpdateHisTransactionReasons = null;
            }
        }
    }
}
