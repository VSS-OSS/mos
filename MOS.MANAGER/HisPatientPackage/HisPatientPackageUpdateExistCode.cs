using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisPatientPackage
{
    partial class HisPatientPackageUpdate : BusinessBase
    {
		private List<HIS_PATIENT_PACKAGE> beforeUpdateHisPatientPackages = new List<HIS_PATIENT_PACKAGE>();
		
        internal HisPatientPackageUpdate()
            : base()
        {

        }

        internal HisPatientPackageUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_PATIENT_PACKAGE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisPatientPackageCheck checker = new HisPatientPackageCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_PATIENT_PACKAGE raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.PATIENT_PACKAGE_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisPatientPackageDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisPatientPackage_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisPatientPackage that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisPatientPackages.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_PATIENT_PACKAGE> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisPatientPackageCheck checker = new HisPatientPackageCheck(param);
                List<HIS_PATIENT_PACKAGE> listRaw = new List<HIS_PATIENT_PACKAGE>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.PATIENT_PACKAGE_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisPatientPackageDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisPatientPackage_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisPatientPackage that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisPatientPackages.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisPatientPackages))
            {
                if (!DAOWorker.HisPatientPackageDAO.UpdateList(this.beforeUpdateHisPatientPackages))
                {
                    LogSystem.Warn("Rollback du lieu HisPatientPackage that bai, can kiem tra lai." + LogUtil.TraceData("HisPatientPackages", this.beforeUpdateHisPatientPackages));
                }
				this.beforeUpdateHisPatientPackages = null;
            }
        }
    }
}
