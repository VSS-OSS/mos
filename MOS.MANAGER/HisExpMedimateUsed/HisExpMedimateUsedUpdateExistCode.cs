using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisExpMedimateUsed
{
    partial class HisExpMedimateUsedUpdate : BusinessBase
    {
		private List<HIS_EXP_MEDIMATE_USED> beforeUpdateHisExpMedimateUseds = new List<HIS_EXP_MEDIMATE_USED>();
		
        internal HisExpMedimateUsedUpdate()
            : base()
        {

        }

        internal HisExpMedimateUsedUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_EXP_MEDIMATE_USED data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisExpMedimateUsedCheck checker = new HisExpMedimateUsedCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_EXP_MEDIMATE_USED raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.EXP_MEDIMATE_USED_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisExpMedimateUsedDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisExpMedimateUsed_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisExpMedimateUsed that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisExpMedimateUseds.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_EXP_MEDIMATE_USED> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisExpMedimateUsedCheck checker = new HisExpMedimateUsedCheck(param);
                List<HIS_EXP_MEDIMATE_USED> listRaw = new List<HIS_EXP_MEDIMATE_USED>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.EXP_MEDIMATE_USED_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisExpMedimateUsedDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisExpMedimateUsed_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisExpMedimateUsed that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisExpMedimateUseds.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisExpMedimateUseds))
            {
                if (!DAOWorker.HisExpMedimateUsedDAO.UpdateList(this.beforeUpdateHisExpMedimateUseds))
                {
                    LogSystem.Warn("Rollback du lieu HisExpMedimateUsed that bai, can kiem tra lai." + LogUtil.TraceData("HisExpMedimateUseds", this.beforeUpdateHisExpMedimateUseds));
                }
				this.beforeUpdateHisExpMedimateUseds = null;
            }
        }
    }
}
