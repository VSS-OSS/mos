using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisStockDataError
{
    partial class HisStockDataErrorUpdate : BusinessBase
    {
		private List<HIS_STOCK_DATA_ERROR> beforeUpdateHisStockDataErrors = new List<HIS_STOCK_DATA_ERROR>();
		
        internal HisStockDataErrorUpdate()
            : base()
        {

        }

        internal HisStockDataErrorUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_STOCK_DATA_ERROR data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisStockDataErrorCheck checker = new HisStockDataErrorCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_STOCK_DATA_ERROR raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {                    
					if (!DAOWorker.HisStockDataErrorDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisStockDataError_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisStockDataError that bai." + LogUtil.TraceData("data", data));
                    }
					this.beforeUpdateHisStockDataErrors.Add(raw);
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

        internal bool UpdateList(List<HIS_STOCK_DATA_ERROR> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisStockDataErrorCheck checker = new HisStockDataErrorCheck(param);
                List<HIS_STOCK_DATA_ERROR> listRaw = new List<HIS_STOCK_DATA_ERROR>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
					if (!DAOWorker.HisStockDataErrorDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisStockDataError_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisStockDataError that bai." + LogUtil.TraceData("listData", listData));
                    }
					
					this.beforeUpdateHisStockDataErrors.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisStockDataErrors))
            {
                if (!DAOWorker.HisStockDataErrorDAO.UpdateList(this.beforeUpdateHisStockDataErrors))
                {
                    LogSystem.Warn("Rollback du lieu HisStockDataError that bai, can kiem tra lai." + LogUtil.TraceData("HisStockDataErrors", this.beforeUpdateHisStockDataErrors));
                }
				this.beforeUpdateHisStockDataErrors = null;
            }
        }
    }
}
