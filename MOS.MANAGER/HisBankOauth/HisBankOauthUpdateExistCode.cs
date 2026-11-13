using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisBankOauth
{
    partial class HisBankOauthUpdate : BusinessBase
    {
		private List<HIS_BANK_OAUTH> beforeUpdateHisBankOauths = new List<HIS_BANK_OAUTH>();
		
        internal HisBankOauthUpdate()
            : base()
        {

        }

        internal HisBankOauthUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_BANK_OAUTH data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisBankOauthCheck checker = new HisBankOauthCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_BANK_OAUTH raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.BANK_OAUTH_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisBankOauthDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisBankOauth_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisBankOauth that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisBankOauths.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_BANK_OAUTH> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisBankOauthCheck checker = new HisBankOauthCheck(param);
                List<HIS_BANK_OAUTH> listRaw = new List<HIS_BANK_OAUTH>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.BANK_OAUTH_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisBankOauthDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisBankOauth_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisBankOauth that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisBankOauths.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisBankOauths))
            {
                if (!DAOWorker.HisBankOauthDAO.UpdateList(this.beforeUpdateHisBankOauths))
                {
                    LogSystem.Warn("Rollback du lieu HisBankOauth that bai, can kiem tra lai." + LogUtil.TraceData("HisBankOauths", this.beforeUpdateHisBankOauths));
                }
				this.beforeUpdateHisBankOauths = null;
            }
        }
    }
}
