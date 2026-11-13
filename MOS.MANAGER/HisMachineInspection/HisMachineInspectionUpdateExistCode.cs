using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisMachineInspection
{
    partial class HisMachineInspectionUpdate : BusinessBase
    {
		private List<HIS_MACHINE_INSPECTION> beforeUpdateHisMachineInspections = new List<HIS_MACHINE_INSPECTION>();
		
        internal HisMachineInspectionUpdate()
            : base()
        {

        }

        internal HisMachineInspectionUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_MACHINE_INSPECTION data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisMachineInspectionCheck checker = new HisMachineInspectionCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_MACHINE_INSPECTION raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.MACHINE_INSPECTION_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisMachineInspectionDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisMachineInspection_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisMachineInspection that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisMachineInspections.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_MACHINE_INSPECTION> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisMachineInspectionCheck checker = new HisMachineInspectionCheck(param);
                List<HIS_MACHINE_INSPECTION> listRaw = new List<HIS_MACHINE_INSPECTION>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.MACHINE_INSPECTION_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisMachineInspectionDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisMachineInspection_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisMachineInspection that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisMachineInspections.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisMachineInspections))
            {
                if (!DAOWorker.HisMachineInspectionDAO.UpdateList(this.beforeUpdateHisMachineInspections))
                {
                    LogSystem.Warn("Rollback du lieu HisMachineInspection that bai, can kiem tra lai." + LogUtil.TraceData("HisMachineInspections", this.beforeUpdateHisMachineInspections));
                }
				this.beforeUpdateHisMachineInspections = null;
            }
        }
    }
}
