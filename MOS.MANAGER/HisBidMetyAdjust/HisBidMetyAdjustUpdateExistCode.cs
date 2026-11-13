using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisBidMetyAdjust
{
    partial class HisBidMetyAdjustUpdate : BusinessBase
    {
		private List<HIS_BID_METY_ADJUST> beforeUpdateHisBidMetyAdjusts = new List<HIS_BID_METY_ADJUST>();
		
        internal HisBidMetyAdjustUpdate()
            : base()
        {

        }

        internal HisBidMetyAdjustUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_BID_METY_ADJUST data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisBidMetyAdjustCheck checker = new HisBidMetyAdjustCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_BID_METY_ADJUST raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.BID_METY_ADJUST_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisBidMetyAdjustDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisBidMetyAdjust_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisBidMetyAdjust that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisBidMetyAdjusts.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_BID_METY_ADJUST> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisBidMetyAdjustCheck checker = new HisBidMetyAdjustCheck(param);
                List<HIS_BID_METY_ADJUST> listRaw = new List<HIS_BID_METY_ADJUST>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.BID_METY_ADJUST_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisBidMetyAdjustDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisBidMetyAdjust_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisBidMetyAdjust that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisBidMetyAdjusts.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisBidMetyAdjusts))
            {
                if (!DAOWorker.HisBidMetyAdjustDAO.UpdateList(this.beforeUpdateHisBidMetyAdjusts))
                {
                    LogSystem.Warn("Rollback du lieu HisBidMetyAdjust that bai, can kiem tra lai." + LogUtil.TraceData("HisBidMetyAdjusts", this.beforeUpdateHisBidMetyAdjusts));
                }
				this.beforeUpdateHisBidMetyAdjusts = null;
            }
        }
    }
}
