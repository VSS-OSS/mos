using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSupplyOrder
{
    partial class HisSupplyOrderCreate : BusinessBase
    {
		private List<HIS_SUPPLY_ORDER> recentHisSupplyOrders = new List<HIS_SUPPLY_ORDER>();
		
        internal HisSupplyOrderCreate()
            : base()
        {

        }

        internal HisSupplyOrderCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_SUPPLY_ORDER data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisSupplyOrderCheck checker = new HisSupplyOrderCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisSupplyOrderDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSupplyOrder_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisSupplyOrder that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisSupplyOrders.Add(data);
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
		
		internal bool CreateList(List<HIS_SUPPLY_ORDER> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisSupplyOrderCheck checker = new HisSupplyOrderCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisSupplyOrderDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSupplyOrder_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisSupplyOrder that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisSupplyOrders.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisSupplyOrders))
            {
                if (!DAOWorker.HisSupplyOrderDAO.TruncateList(this.recentHisSupplyOrders))
                {
                    LogSystem.Warn("Rollback du lieu HisSupplyOrder that bai, can kiem tra lai." + LogUtil.TraceData("recentHisSupplyOrders", this.recentHisSupplyOrders));
                }
				this.recentHisSupplyOrders = null;
            }
        }
    }
}
