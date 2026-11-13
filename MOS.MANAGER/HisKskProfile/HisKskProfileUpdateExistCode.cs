using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisKskProfile
{
    partial class HisKskProfileUpdate : BusinessBase
    {
		private List<HIS_KSK_PROFILE> beforeUpdateHisKskProfiles = new List<HIS_KSK_PROFILE>();
		
        internal HisKskProfileUpdate()
            : base()
        {

        }

        internal HisKskProfileUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_KSK_PROFILE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisKskProfileCheck checker = new HisKskProfileCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_KSK_PROFILE raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.TDL_PATIENT_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisKskProfileDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisKskProfile_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisKskProfile that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisKskProfiles.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_KSK_PROFILE> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisKskProfileCheck checker = new HisKskProfileCheck(param);
                List<HIS_KSK_PROFILE> listRaw = new List<HIS_KSK_PROFILE>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.TDL_PATIENT_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisKskProfileDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisKskProfile_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisKskProfile that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisKskProfiles.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisKskProfiles))
            {
                if (!DAOWorker.HisKskProfileDAO.UpdateList(this.beforeUpdateHisKskProfiles))
                {
                    LogSystem.Warn("Rollback du lieu HisKskProfile that bai, can kiem tra lai." + LogUtil.TraceData("HisKskProfiles", this.beforeUpdateHisKskProfiles));
                }
				this.beforeUpdateHisKskProfiles = null;
            }
        }
    }
}
