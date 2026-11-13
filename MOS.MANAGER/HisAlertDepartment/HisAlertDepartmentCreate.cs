using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisAlertDepartment
{
    partial class HisAlertDepartmentCreate : BusinessBase
    {
		private List<HIS_ALERT_DEPARTMENT> recentHisAlertDepartments = new List<HIS_ALERT_DEPARTMENT>();
		
        internal HisAlertDepartmentCreate()
            : base()
        {

        }

        internal HisAlertDepartmentCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_ALERT_DEPARTMENT data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisAlertDepartmentCheck checker = new HisAlertDepartmentCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisAlertDepartmentDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisAlertDepartment_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisAlertDepartment that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisAlertDepartments.Add(data);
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
		
		internal bool CreateList(List<HIS_ALERT_DEPARTMENT> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisAlertDepartmentCheck checker = new HisAlertDepartmentCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisAlertDepartmentDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisAlertDepartment_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisAlertDepartment that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisAlertDepartments.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisAlertDepartments))
            {
                if (!DAOWorker.HisAlertDepartmentDAO.TruncateList(this.recentHisAlertDepartments))
                {
                    LogSystem.Warn("Rollback du lieu HisAlertDepartment that bai, can kiem tra lai." + LogUtil.TraceData("recentHisAlertDepartments", this.recentHisAlertDepartments));
                }
				this.recentHisAlertDepartments = null;
            }
        }
    }
}
