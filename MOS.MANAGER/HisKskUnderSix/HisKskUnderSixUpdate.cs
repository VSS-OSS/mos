using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisKskUnderSix
{
    partial class HisKskUnderSixUpdate : BusinessBase
    {
		private List<HIS_KSK_UNDER_SIX> beforeUpdateHisKskUnderSixs = new List<HIS_KSK_UNDER_SIX>();
		
        internal HisKskUnderSixUpdate()
            : base()
        {

        }

        internal HisKskUnderSixUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_KSK_UNDER_SIX data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisKskUnderSixCheck checker = new HisKskUnderSixCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_KSK_UNDER_SIX raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {                    
					if (!DAOWorker.HisKskUnderSixDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisKskUnderSix_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisKskUnderSix that bai." + LogUtil.TraceData("data", data));
                    }
					this.beforeUpdateHisKskUnderSixs.Add(raw);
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

        internal bool UpdateList(List<HIS_KSK_UNDER_SIX> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisKskUnderSixCheck checker = new HisKskUnderSixCheck(param);
                List<HIS_KSK_UNDER_SIX> listRaw = new List<HIS_KSK_UNDER_SIX>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
					if (!DAOWorker.HisKskUnderSixDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisKskUnderSix_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisKskUnderSix that bai." + LogUtil.TraceData("listData", listData));
                    }
					
					this.beforeUpdateHisKskUnderSixs.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisKskUnderSixs))
            {
                if (!DAOWorker.HisKskUnderSixDAO.UpdateList(this.beforeUpdateHisKskUnderSixs))
                {
                    LogSystem.Warn("Rollback du lieu HisKskUnderSix that bai, can kiem tra lai." + LogUtil.TraceData("HisKskUnderSixs", this.beforeUpdateHisKskUnderSixs));
                }
				this.beforeUpdateHisKskUnderSixs = null;
            }
        }
    }
}
