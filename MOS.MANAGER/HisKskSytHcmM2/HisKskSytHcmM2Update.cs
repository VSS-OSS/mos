using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisKskSytHcmM2
{
    partial class HisKskSytHcmM2Update : BusinessBase
    {
		private List<HIS_KSK_SYT_HCM_M2> beforeUpdateHisKskSytHcmM2s = new List<HIS_KSK_SYT_HCM_M2>();
		
        internal HisKskSytHcmM2Update()
            : base()
        {

        }

        internal HisKskSytHcmM2Update(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_KSK_SYT_HCM_M2 data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisKskSytHcmM2Check checker = new HisKskSytHcmM2Check(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_KSK_SYT_HCM_M2 raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.IsNotChangeKskUnderEighteen(data, raw);
                if (valid)
                {
					if (!DAOWorker.HisKskSytHcmM2DAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisKskSytHcmM2_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisKskSytHcmM2 that bai." + LogUtil.TraceData("data", data));
                    }
					this.beforeUpdateHisKskSytHcmM2s.Add(raw);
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

        internal bool UpdateList(List<HIS_KSK_SYT_HCM_M2> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisKskSytHcmM2Check checker = new HisKskSytHcmM2Check(param);
                List<HIS_KSK_SYT_HCM_M2> listRaw = new List<HIS_KSK_SYT_HCM_M2>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    HIS_KSK_SYT_HCM_M2 raw = valid ? listRaw.FirstOrDefault(o => o.ID == data.ID) : null;
                    valid = valid && raw != null && checker.IsNotChangeKskUnderEighteen(data, raw);
                }
                if (valid)
                {
					if (!DAOWorker.HisKskSytHcmM2DAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisKskSytHcmM2_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisKskSytHcmM2 that bai." + LogUtil.TraceData("listData", listData));
                    }
					
					this.beforeUpdateHisKskSytHcmM2s.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisKskSytHcmM2s))
            {
                if (!DAOWorker.HisKskSytHcmM2DAO.UpdateList(this.beforeUpdateHisKskSytHcmM2s))
                {
                    LogSystem.Warn("Rollback du lieu HisKskSytHcmM2 that bai, can kiem tra lai." + LogUtil.TraceData("HisKskSytHcmM2s", this.beforeUpdateHisKskSytHcmM2s));
                }
				this.beforeUpdateHisKskSytHcmM2s = null;
            }
        }
    }
}
