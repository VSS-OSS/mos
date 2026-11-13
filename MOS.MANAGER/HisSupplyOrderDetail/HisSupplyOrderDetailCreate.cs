using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSupplyOrderDetail
{
    partial class HisSupplyOrderDetailCreate : BusinessBase
    {
		private List<HIS_SUPPLY_ORDER_DETAIL> recentHisSupplyOrderDetails = new List<HIS_SUPPLY_ORDER_DETAIL>();
		
        internal HisSupplyOrderDetailCreate()
            : base()
        {

        }

        internal HisSupplyOrderDetailCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_SUPPLY_ORDER_DETAIL data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisSupplyOrderDetailCheck checker = new HisSupplyOrderDetailCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisSupplyOrderDetailDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSupplyOrderDetail_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisSupplyOrderDetail that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisSupplyOrderDetails.Add(data);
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
		
		internal bool CreateList(List<HIS_SUPPLY_ORDER_DETAIL> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisSupplyOrderDetailCheck checker = new HisSupplyOrderDetailCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisSupplyOrderDetailDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSupplyOrderDetail_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisSupplyOrderDetail that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisSupplyOrderDetails.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisSupplyOrderDetails))
            {
                if (!DAOWorker.HisSupplyOrderDetailDAO.TruncateList(this.recentHisSupplyOrderDetails))
                {
                    LogSystem.Warn("Rollback du lieu HisSupplyOrderDetail that bai, can kiem tra lai." + LogUtil.TraceData("recentHisSupplyOrderDetails", this.recentHisSupplyOrderDetails));
                }
				this.recentHisSupplyOrderDetails = null;
            }
        }
    }
}
