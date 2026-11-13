using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisSupplyOrder
{
    partial class HisSupplyOrderUpdate : BusinessBase
    {
		private List<HIS_SUPPLY_ORDER> beforeUpdateHisSupplyOrders = new List<HIS_SUPPLY_ORDER>();
		
        internal HisSupplyOrderUpdate()
            : base()
        {

        }

        internal HisSupplyOrderUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_SUPPLY_ORDER data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisSupplyOrderCheck checker = new HisSupplyOrderCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_SUPPLY_ORDER raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {                    
					if (!DAOWorker.HisSupplyOrderDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSupplyOrder_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisSupplyOrder that bai." + LogUtil.TraceData("data", data));
                    }
					this.beforeUpdateHisSupplyOrders.Add(raw);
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

        internal bool UpdateList(List<HIS_SUPPLY_ORDER> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisSupplyOrderCheck checker = new HisSupplyOrderCheck(param);
                List<HIS_SUPPLY_ORDER> listRaw = new List<HIS_SUPPLY_ORDER>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
					if (!DAOWorker.HisSupplyOrderDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSupplyOrder_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisSupplyOrder that bai." + LogUtil.TraceData("listData", listData));
                    }
					
					this.beforeUpdateHisSupplyOrders.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisSupplyOrders))
            {
                if (!DAOWorker.HisSupplyOrderDAO.UpdateList(this.beforeUpdateHisSupplyOrders))
                {
                    LogSystem.Warn("Rollback du lieu HisSupplyOrder that bai, can kiem tra lai." + LogUtil.TraceData("HisSupplyOrders", this.beforeUpdateHisSupplyOrders));
                }
				this.beforeUpdateHisSupplyOrders = null;
            }
        }
    }
}
