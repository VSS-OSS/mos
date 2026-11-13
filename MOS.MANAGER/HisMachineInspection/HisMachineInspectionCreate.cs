using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisMachineInspection
{
    partial class HisMachineInspectionCreate : BusinessBase
    {
		private List<HIS_MACHINE_INSPECTION> recentHisMachineInspections = new List<HIS_MACHINE_INSPECTION>();
		
        internal HisMachineInspectionCreate()
            : base()
        {

        }

        internal HisMachineInspectionCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_MACHINE_INSPECTION data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisMachineInspectionCheck checker = new HisMachineInspectionCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisMachineInspectionDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisMachineInspection_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisMachineInspection that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisMachineInspections.Add(data);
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
		
		internal bool CreateList(List<HIS_MACHINE_INSPECTION> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisMachineInspectionCheck checker = new HisMachineInspectionCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisMachineInspectionDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisMachineInspection_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisMachineInspection that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisMachineInspections.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisMachineInspections))
            {
                if (!DAOWorker.HisMachineInspectionDAO.TruncateList(this.recentHisMachineInspections))
                {
                    LogSystem.Warn("Rollback du lieu HisMachineInspection that bai, can kiem tra lai." + LogUtil.TraceData("recentHisMachineInspections", this.recentHisMachineInspections));
                }
				this.recentHisMachineInspections = null;
            }
        }
    }
}
