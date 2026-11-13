using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTransactionPayform
{
    partial class HisTransactionPayformCreate : BusinessBase
    {
		private List<HIS_TRANSACTION_PAYFORM> recentHisTransactionPayforms = new List<HIS_TRANSACTION_PAYFORM>();
		
        internal HisTransactionPayformCreate()
            : base()
        {

        }

        internal HisTransactionPayformCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_TRANSACTION_PAYFORM data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisTransactionPayformCheck checker = new HisTransactionPayformCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisTransactionPayformDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisTransactionPayform_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisTransactionPayform that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisTransactionPayforms.Add(data);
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
		
		internal bool CreateList(List<HIS_TRANSACTION_PAYFORM> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisTransactionPayformCheck checker = new HisTransactionPayformCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisTransactionPayformDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisTransactionPayform_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisTransactionPayform that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisTransactionPayforms.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisTransactionPayforms))
            {
                if (!DAOWorker.HisTransactionPayformDAO.TruncateList(this.recentHisTransactionPayforms))
                {
                    LogSystem.Warn("Rollback du lieu HisTransactionPayform that bai, can kiem tra lai." + LogUtil.TraceData("recentHisTransactionPayforms", this.recentHisTransactionPayforms));
                }
				this.recentHisTransactionPayforms = null;
            }
        }
    }
}
