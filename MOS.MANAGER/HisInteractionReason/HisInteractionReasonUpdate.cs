using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisInteractionReason
{
    partial class HisInteractionReasonUpdate : BusinessBase
    {
		private List<HIS_INTERACTION_REASON> beforeUpdateHisInteractionReasons = new List<HIS_INTERACTION_REASON>();
		
        internal HisInteractionReasonUpdate()
            : base()
        {

        }

        internal HisInteractionReasonUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_INTERACTION_REASON data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisInteractionReasonCheck checker = new HisInteractionReasonCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_INTERACTION_REASON raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.INTERACTION_REASON_CODE, data.ID);
                valid = valid && checker.ExistsName(data.INTERACTION_REASON_NAME, data.ID);
                if (valid)
                {                    
					if (!DAOWorker.HisInteractionReasonDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisInteractionReason_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisInteractionReason that bai." + LogUtil.TraceData("data", data));
                    }
					this.beforeUpdateHisInteractionReasons.Add(raw);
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

        internal bool UpdateList(List<HIS_INTERACTION_REASON> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisInteractionReasonCheck checker = new HisInteractionReasonCheck(param);
                List<HIS_INTERACTION_REASON> listRaw = new List<HIS_INTERACTION_REASON>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.INTERACTION_REASON_CODE, data.ID);
                    valid = valid && checker.ExistsName(data.INTERACTION_REASON_NAME, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisInteractionReasonDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisInteractionReason_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisInteractionReason that bai." + LogUtil.TraceData("listData", listData));
                    }
					
					this.beforeUpdateHisInteractionReasons.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisInteractionReasons))
            {
                if (!DAOWorker.HisInteractionReasonDAO.UpdateList(this.beforeUpdateHisInteractionReasons))
                {
                    LogSystem.Warn("Rollback du lieu HisInteractionReason that bai, can kiem tra lai." + LogUtil.TraceData("HisInteractionReasons", this.beforeUpdateHisInteractionReasons));
                }
				this.beforeUpdateHisInteractionReasons = null;
            }
        }
    }
}
