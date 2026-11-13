using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisPatientPackageDt
{
    partial class HisPatientPackageDtCreate : BusinessBase
    {
		private List<HIS_PATIENT_PACKAGE_DT> recentHisPatientPackageDts = new List<HIS_PATIENT_PACKAGE_DT>();
		
        internal HisPatientPackageDtCreate()
            : base()
        {

        }

        internal HisPatientPackageDtCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_PATIENT_PACKAGE_DT data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisPatientPackageDtCheck checker = new HisPatientPackageDtCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisPatientPackageDtDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisPatientPackageDt_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisPatientPackageDt that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisPatientPackageDts.Add(data);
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
		
		internal bool CreateList(List<HIS_PATIENT_PACKAGE_DT> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisPatientPackageDtCheck checker = new HisPatientPackageDtCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisPatientPackageDtDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisPatientPackageDt_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisPatientPackageDt that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisPatientPackageDts.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisPatientPackageDts))
            {
                if (!DAOWorker.HisPatientPackageDtDAO.TruncateList(this.recentHisPatientPackageDts))
                {
                    LogSystem.Warn("Rollback du lieu HisPatientPackageDt that bai, can kiem tra lai." + LogUtil.TraceData("recentHisPatientPackageDts", this.recentHisPatientPackageDts));
                }
				this.recentHisPatientPackageDts = null;
            }
        }
    }
}
