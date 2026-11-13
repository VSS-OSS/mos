using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisBidMatyAdjust
{
    partial class HisBidMatyAdjustUpdate : BusinessBase
    {
		private List<HIS_BID_MATY_ADJUST> beforeUpdateHisBidMatyAdjusts = new List<HIS_BID_MATY_ADJUST>();
		
        internal HisBidMatyAdjustUpdate()
            : base()
        {

        }

        internal HisBidMatyAdjustUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_BID_MATY_ADJUST data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisBidMatyAdjustCheck checker = new HisBidMatyAdjustCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_BID_MATY_ADJUST raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.BID_MATY_ADJUST_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisBidMatyAdjustDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisBidMatyAdjust_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisBidMatyAdjust that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisBidMatyAdjusts.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_BID_MATY_ADJUST> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisBidMatyAdjustCheck checker = new HisBidMatyAdjustCheck(param);
                List<HIS_BID_MATY_ADJUST> listRaw = new List<HIS_BID_MATY_ADJUST>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.BID_MATY_ADJUST_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisBidMatyAdjustDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisBidMatyAdjust_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisBidMatyAdjust that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisBidMatyAdjusts.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisBidMatyAdjusts))
            {
                if (!DAOWorker.HisBidMatyAdjustDAO.UpdateList(this.beforeUpdateHisBidMatyAdjusts))
                {
                    LogSystem.Warn("Rollback du lieu HisBidMatyAdjust that bai, can kiem tra lai." + LogUtil.TraceData("HisBidMatyAdjusts", this.beforeUpdateHisBidMatyAdjusts));
                }
				this.beforeUpdateHisBidMatyAdjusts = null;
            }
        }
    }
}
