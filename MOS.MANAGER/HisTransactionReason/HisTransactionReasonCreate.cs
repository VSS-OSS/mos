using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTransactionReason
{
    partial class HisTransactionReasonCreate : BusinessBase
    {
		private List<HIS_TRANSACTION_REASON> recentHisTransactionReasons = new List<HIS_TRANSACTION_REASON>();
		
        internal HisTransactionReasonCreate()
            : base()
        {

        }

        internal HisTransactionReasonCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_TRANSACTION_REASON data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisTransactionReasonCheck checker = new HisTransactionReasonCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisTransactionReasonDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisTransactionReason_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisTransactionReason that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisTransactionReasons.Add(data);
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
		
		internal bool CreateList(List<HIS_TRANSACTION_REASON> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisTransactionReasonCheck checker = new HisTransactionReasonCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisTransactionReasonDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisTransactionReason_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisTransactionReason that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisTransactionReasons.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisTransactionReasons))
            {
                if (!DAOWorker.HisTransactionReasonDAO.TruncateList(this.recentHisTransactionReasons))
                {
                    LogSystem.Warn("Rollback du lieu HisTransactionReason that bai, can kiem tra lai." + LogUtil.TraceData("recentHisTransactionReasons", this.recentHisTransactionReasons));
                }
				this.recentHisTransactionReasons = null;
            }
        }
    }
}
