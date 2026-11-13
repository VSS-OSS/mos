using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisKskProfile
{
    partial class HisKskProfileCreate : BusinessBase
    {
		private List<HIS_KSK_PROFILE> recentHisKskProfiles = new List<HIS_KSK_PROFILE>();
		
        internal HisKskProfileCreate()
            : base()
        {

        }

        internal HisKskProfileCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_KSK_PROFILE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisKskProfileCheck checker = new HisKskProfileCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                valid = valid && checker.ExistsCode(data.TDL_PATIENT_CODE, null);
                if (valid)
                {
					if (!DAOWorker.HisKskProfileDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisKskProfile_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisKskProfile that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisKskProfiles.Add(data);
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
            if (IsNotNullOrEmpty(this.recentHisKskProfiles))
            {
                if (!DAOWorker.HisKskProfileDAO.TruncateList(this.recentHisKskProfiles))
                {
                    LogSystem.Warn("Rollback du lieu HisKskProfile that bai, can kiem tra lai." + LogUtil.TraceData("recentHisKskProfiles", this.recentHisKskProfiles));
                }
				this.recentHisKskProfiles = null;
            }
        }
    }
}
