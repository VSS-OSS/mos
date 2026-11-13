using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisMimsPatientProfile
{
    partial class HisMimsPatientProfileCreate : BusinessBase
    {
		private List<HIS_MIMS_PATIENT_PROFILE> recentHisMimsPatientProfiles = new List<HIS_MIMS_PATIENT_PROFILE>();

        internal HisMimsPatientProfileCreate()
            : base()
        {

        }

        internal HisMimsPatientProfileCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_MIMS_PATIENT_PROFILE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisMimsPatientProfileCheck checker = new HisMimsPatientProfileCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisMimsPatientProfileDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisMimsPatientProfile_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisMimsPatientProfile that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisMimsPatientProfiles.Add(data);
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

		internal bool CreateList(List<HIS_MIMS_PATIENT_PROFILE> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisMimsPatientProfileCheck checker = new HisMimsPatientProfileCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisMimsPatientProfileDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisMimsPatientProfile_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisMimsPatientProfile that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisMimsPatientProfiles.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisMimsPatientProfiles))
            {
                if (!DAOWorker.HisMimsPatientProfileDAO.TruncateList(this.recentHisMimsPatientProfiles))
                {
                    LogSystem.Warn("Rollback du lieu HisMimsPatientProfile that bai, can kiem tra lai." + LogUtil.TraceData("recentHisMimsPatientProfiles", this.recentHisMimsPatientProfiles));
                }
				this.recentHisMimsPatientProfiles = null;
            }
        }
    }
}
