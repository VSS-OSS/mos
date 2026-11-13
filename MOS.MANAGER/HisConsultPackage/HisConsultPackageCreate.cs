using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisConsultPackage
{
    partial class HisConsultPackageCreate : BusinessBase
    {
		private List<HIS_CONSULT_PACKAGE> recentHisConsultPackages = new List<HIS_CONSULT_PACKAGE>();
		
        internal HisConsultPackageCreate()
            : base()
        {

        }

        internal HisConsultPackageCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_CONSULT_PACKAGE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisConsultPackageCheck checker = new HisConsultPackageCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisConsultPackageDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisConsultPackage_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisConsultPackage that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisConsultPackages.Add(data);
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
		
		internal bool CreateList(List<HIS_CONSULT_PACKAGE> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisConsultPackageCheck checker = new HisConsultPackageCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisConsultPackageDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisConsultPackage_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisConsultPackage that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisConsultPackages.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisConsultPackages))
            {
                if (!DAOWorker.HisConsultPackageDAO.TruncateList(this.recentHisConsultPackages))
                {
                    LogSystem.Warn("Rollback du lieu HisConsultPackage that bai, can kiem tra lai." + LogUtil.TraceData("recentHisConsultPackages", this.recentHisConsultPackages));
                }
				this.recentHisConsultPackages = null;
            }
        }
    }
}
