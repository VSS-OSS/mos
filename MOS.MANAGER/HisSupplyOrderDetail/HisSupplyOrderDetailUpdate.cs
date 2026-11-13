using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisSupplyOrderDetail
{
    partial class HisSupplyOrderDetailUpdate : BusinessBase
    {
		private List<HIS_SUPPLY_ORDER_DETAIL> beforeUpdateHisSupplyOrderDetails = new List<HIS_SUPPLY_ORDER_DETAIL>();
		
        internal HisSupplyOrderDetailUpdate()
            : base()
        {

        }

        internal HisSupplyOrderDetailUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_SUPPLY_ORDER_DETAIL data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisSupplyOrderDetailCheck checker = new HisSupplyOrderDetailCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_SUPPLY_ORDER_DETAIL raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {                    
					if (!DAOWorker.HisSupplyOrderDetailDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSupplyOrderDetail_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisSupplyOrderDetail that bai." + LogUtil.TraceData("data", data));
                    }
					this.beforeUpdateHisSupplyOrderDetails.Add(raw);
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

        internal bool UpdateList(List<HIS_SUPPLY_ORDER_DETAIL> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisSupplyOrderDetailCheck checker = new HisSupplyOrderDetailCheck(param);
                List<HIS_SUPPLY_ORDER_DETAIL> listRaw = new List<HIS_SUPPLY_ORDER_DETAIL>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
					if (!DAOWorker.HisSupplyOrderDetailDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSupplyOrderDetail_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisSupplyOrderDetail that bai." + LogUtil.TraceData("listData", listData));
                    }
					
					this.beforeUpdateHisSupplyOrderDetails.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisSupplyOrderDetails))
            {
                if (!DAOWorker.HisSupplyOrderDetailDAO.UpdateList(this.beforeUpdateHisSupplyOrderDetails))
                {
                    LogSystem.Warn("Rollback du lieu HisSupplyOrderDetail that bai, can kiem tra lai." + LogUtil.TraceData("HisSupplyOrderDetails", this.beforeUpdateHisSupplyOrderDetails));
                }
				this.beforeUpdateHisSupplyOrderDetails = null;
            }
        }
    }
}
