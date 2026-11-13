using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisKskMental
{
    partial class HisKskMentalUpdate : BusinessBase
    {
		private List<HIS_KSK_MENTAL> beforeUpdateHisKskMentals = new List<HIS_KSK_MENTAL>();
		
        internal HisKskMentalUpdate()
            : base()
        {

        }

        internal HisKskMentalUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_KSK_MENTAL data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisKskMentalCheck checker = new HisKskMentalCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_KSK_MENTAL raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {                    
					if (!DAOWorker.HisKskMentalDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisKskMental_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisKskMental that bai." + LogUtil.TraceData("data", data));
                    }
					this.beforeUpdateHisKskMentals.Add(raw);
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

        internal bool UpdateList(List<HIS_KSK_MENTAL> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisKskMentalCheck checker = new HisKskMentalCheck(param);
                List<HIS_KSK_MENTAL> listRaw = new List<HIS_KSK_MENTAL>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
					if (!DAOWorker.HisKskMentalDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisKskMental_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisKskMental that bai." + LogUtil.TraceData("listData", listData));
                    }
					
					this.beforeUpdateHisKskMentals.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisKskMentals))
            {
                if (!DAOWorker.HisKskMentalDAO.UpdateList(this.beforeUpdateHisKskMentals))
                {
                    LogSystem.Warn("Rollback du lieu HisKskMental that bai, can kiem tra lai." + LogUtil.TraceData("HisKskMentals", this.beforeUpdateHisKskMentals));
                }
				this.beforeUpdateHisKskMentals = null;
            }
        }
    }
}
