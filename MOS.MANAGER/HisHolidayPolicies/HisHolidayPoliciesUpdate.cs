using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisHolidayPolicies
{
    partial class HisHolidayPoliciesUpdate : BusinessBase
    {
		private List<HIS_HOLIDAY_POLICIES> beforeUpdateHisHolidayPoliciess = new List<HIS_HOLIDAY_POLICIES>();
		
        internal HisHolidayPoliciesUpdate()
            : base()
        {

        }

        internal HisHolidayPoliciesUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_HOLIDAY_POLICIES data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisHolidayPoliciesCheck checker = new HisHolidayPoliciesCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_HOLIDAY_POLICIES raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ValidDuplicate(data);
                if (valid)
                {                    
					if (!DAOWorker.HisHolidayPoliciesDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisHolidayPolicies_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisHolidayPolicies that bai." + LogUtil.TraceData("data", data));
                    }
					this.beforeUpdateHisHolidayPoliciess.Add(raw);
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

        internal bool UpdateList(List<HIS_HOLIDAY_POLICIES> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisHolidayPoliciesCheck checker = new HisHolidayPoliciesCheck(param);
                List<HIS_HOLIDAY_POLICIES> listRaw = new List<HIS_HOLIDAY_POLICIES>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ValidDuplicate(data);
                }
                if (valid)
                {
					if (!DAOWorker.HisHolidayPoliciesDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisHolidayPolicies_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisHolidayPolicies that bai." + LogUtil.TraceData("listData", listData));
                    }
					
					this.beforeUpdateHisHolidayPoliciess.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisHolidayPoliciess))
            {
                if (!DAOWorker.HisHolidayPoliciesDAO.UpdateList(this.beforeUpdateHisHolidayPoliciess))
                {
                    LogSystem.Warn("Rollback du lieu HisHolidayPolicies that bai, can kiem tra lai." + LogUtil.TraceData("HisHolidayPoliciess", this.beforeUpdateHisHolidayPoliciess));
                }
				this.beforeUpdateHisHolidayPoliciess = null;
            }
        }
    }
}
