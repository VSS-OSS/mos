using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisMimsPatientProfile
{
    partial class HisMimsPatientProfileUpdate : BusinessBase
    {
		private List<HIS_MIMS_PATIENT_PROFILE> beforeUpdateHisMimsPatientProfiles = new List<HIS_MIMS_PATIENT_PROFILE>();

        internal HisMimsPatientProfileUpdate()
            : base()
        {

        }

        internal HisMimsPatientProfileUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_MIMS_PATIENT_PROFILE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisMimsPatientProfileCheck checker = new HisMimsPatientProfileCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_MIMS_PATIENT_PROFILE raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
					if (!DAOWorker.HisMimsPatientProfileDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisMimsPatientProfile_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisMimsPatientProfile that bai." + LogUtil.TraceData("data", data));
                    }
					this.beforeUpdateHisMimsPatientProfiles.Add(raw);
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

        internal bool UpdateList(List<HIS_MIMS_PATIENT_PROFILE> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisMimsPatientProfileCheck checker = new HisMimsPatientProfileCheck(param);
                List<HIS_MIMS_PATIENT_PROFILE> listRaw = new List<HIS_MIMS_PATIENT_PROFILE>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
					if (!DAOWorker.HisMimsPatientProfileDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisMimsPatientProfile_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisMimsPatientProfile that bai." + LogUtil.TraceData("listData", listData));
                    }

					this.beforeUpdateHisMimsPatientProfiles.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisMimsPatientProfiles))
            {
                if (!DAOWorker.HisMimsPatientProfileDAO.UpdateList(this.beforeUpdateHisMimsPatientProfiles))
                {
                    LogSystem.Warn("Rollback du lieu HisMimsPatientProfile that bai, can kiem tra lai." + LogUtil.TraceData("HisMimsPatientProfiles", this.beforeUpdateHisMimsPatientProfiles));
                }
				this.beforeUpdateHisMimsPatientProfiles = null;
            }
        }
    }
}
