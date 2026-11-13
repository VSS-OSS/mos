using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisStockDataError
{
    partial class HisStockDataErrorCreate : BusinessBase
    {
		private List<HIS_STOCK_DATA_ERROR> recentHisStockDataErrors = new List<HIS_STOCK_DATA_ERROR>();
		
        internal HisStockDataErrorCreate()
            : base()
        {

        }

        internal HisStockDataErrorCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_STOCK_DATA_ERROR data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisStockDataErrorCheck checker = new HisStockDataErrorCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisStockDataErrorDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisStockDataError_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisStockDataError that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisStockDataErrors.Add(data);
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
		
		internal bool CreateList(List<HIS_STOCK_DATA_ERROR> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisStockDataErrorCheck checker = new HisStockDataErrorCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisStockDataErrorDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisStockDataError_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisStockDataError that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisStockDataErrors.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisStockDataErrors))
            {
                if (!DAOWorker.HisStockDataErrorDAO.TruncateList(this.recentHisStockDataErrors))
                {
                    LogSystem.Warn("Rollback du lieu HisStockDataError that bai, can kiem tra lai." + LogUtil.TraceData("recentHisStockDataErrors", this.recentHisStockDataErrors));
                }
				this.recentHisStockDataErrors = null;
            }
        }
    }
}
