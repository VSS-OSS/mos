using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisHolidayPolicies
{
    partial class HisHolidayPoliciesCreate : BusinessBase
    {
		private List<HIS_HOLIDAY_POLICIES> recentHisHolidayPoliciess = new List<HIS_HOLIDAY_POLICIES>();
		
        internal HisHolidayPoliciesCreate()
            : base()
        {

        }

        internal HisHolidayPoliciesCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_HOLIDAY_POLICIES data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisHolidayPoliciesCheck checker = new HisHolidayPoliciesCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                valid = valid && checker.ExistsCode(data.HOLIDAY_POLICIES_CODE, null);
                valid = valid && checker.ValidDuplicate(data);

                if (valid)
                {
					if (!DAOWorker.HisHolidayPoliciesDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisHolidayPolicies_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisHolidayPolicies that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisHolidayPoliciess.Add(data);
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
            if (IsNotNullOrEmpty(this.recentHisHolidayPoliciess))
            {
                if (!DAOWorker.HisHolidayPoliciesDAO.TruncateList(this.recentHisHolidayPoliciess))
                {
                    LogSystem.Warn("Rollback du lieu HisHolidayPolicies that bai, can kiem tra lai." + LogUtil.TraceData("recentHisHolidayPoliciess", this.recentHisHolidayPoliciess));
                }
				this.recentHisHolidayPoliciess = null;
            }
        }
    }
}
