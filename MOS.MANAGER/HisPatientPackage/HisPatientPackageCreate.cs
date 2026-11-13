using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisPatientPackage
{
    partial class HisPatientPackageCreate : BusinessBase
    {
		private List<HIS_PATIENT_PACKAGE> recentHisPatientPackages = new List<HIS_PATIENT_PACKAGE>();
		
        internal HisPatientPackageCreate()
            : base()
        {

        }

        internal HisPatientPackageCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_PATIENT_PACKAGE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisPatientPackageCheck checker = new HisPatientPackageCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisPatientPackageDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisPatientPackage_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisPatientPackage that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisPatientPackages.Add(data);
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
		
		internal bool CreateList(List<HIS_PATIENT_PACKAGE> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisPatientPackageCheck checker = new HisPatientPackageCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisPatientPackageDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisPatientPackage_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisPatientPackage that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisPatientPackages.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisPatientPackages))
            {
                if (!DAOWorker.HisPatientPackageDAO.TruncateList(this.recentHisPatientPackages))
                {
                    LogSystem.Warn("Rollback du lieu HisPatientPackage that bai, can kiem tra lai." + LogUtil.TraceData("recentHisPatientPackages", this.recentHisPatientPackages));
                }
				this.recentHisPatientPackages = null;
            }
        }
    }
}
