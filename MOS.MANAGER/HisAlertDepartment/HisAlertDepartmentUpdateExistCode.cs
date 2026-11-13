using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisAlertDepartment
{
    partial class HisAlertDepartmentUpdate : BusinessBase
    {
		private List<HIS_ALERT_DEPARTMENT> beforeUpdateHisAlertDepartments = new List<HIS_ALERT_DEPARTMENT>();
		
        internal HisAlertDepartmentUpdate()
            : base()
        {

        }

        internal HisAlertDepartmentUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_ALERT_DEPARTMENT data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisAlertDepartmentCheck checker = new HisAlertDepartmentCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_ALERT_DEPARTMENT raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.ALERT_DEPARTMENT_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisAlertDepartmentDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisAlertDepartment_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisAlertDepartment that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisAlertDepartments.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_ALERT_DEPARTMENT> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisAlertDepartmentCheck checker = new HisAlertDepartmentCheck(param);
                List<HIS_ALERT_DEPARTMENT> listRaw = new List<HIS_ALERT_DEPARTMENT>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.ALERT_DEPARTMENT_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisAlertDepartmentDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisAlertDepartment_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisAlertDepartment that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisAlertDepartments.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisAlertDepartments))
            {
                if (!DAOWorker.HisAlertDepartmentDAO.UpdateList(this.beforeUpdateHisAlertDepartments))
                {
                    LogSystem.Warn("Rollback du lieu HisAlertDepartment that bai, can kiem tra lai." + LogUtil.TraceData("HisAlertDepartments", this.beforeUpdateHisAlertDepartments));
                }
				this.beforeUpdateHisAlertDepartments = null;
            }
        }
    }
}
