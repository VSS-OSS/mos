using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisKskSytHcm
{
    partial class HisKskSytHcmUpdate : BusinessBase
    {
		private List<HIS_KSK_SYT_HCM> beforeUpdateHisKskSytHcms = new List<HIS_KSK_SYT_HCM>();
		
        internal HisKskSytHcmUpdate()
            : base()
        {

        }

        internal HisKskSytHcmUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_KSK_SYT_HCM data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisKskSytHcmCheck checker = new HisKskSytHcmCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_KSK_SYT_HCM raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {                    
					if (!DAOWorker.HisKskSytHcmDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisKskSytHcm_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisKskSytHcm that bai." + LogUtil.TraceData("data", data));
                    }
					this.beforeUpdateHisKskSytHcms.Add(raw);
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

        internal bool UpdateList(List<HIS_KSK_SYT_HCM> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisKskSytHcmCheck checker = new HisKskSytHcmCheck(param);
                List<HIS_KSK_SYT_HCM> listRaw = new List<HIS_KSK_SYT_HCM>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
					if (!DAOWorker.HisKskSytHcmDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisKskSytHcm_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisKskSytHcm that bai." + LogUtil.TraceData("listData", listData));
                    }
					
					this.beforeUpdateHisKskSytHcms.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisKskSytHcms))
            {
                if (!DAOWorker.HisKskSytHcmDAO.UpdateList(this.beforeUpdateHisKskSytHcms))
                {
                    LogSystem.Warn("Rollback du lieu HisKskSytHcm that bai, can kiem tra lai." + LogUtil.TraceData("HisKskSytHcms", this.beforeUpdateHisKskSytHcms));
                }
				this.beforeUpdateHisKskSytHcms = null;
            }
        }
    }
}
