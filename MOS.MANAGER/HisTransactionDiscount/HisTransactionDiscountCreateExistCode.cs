using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTransactionDiscount
{
    partial class HisTransactionDiscountCreate : BusinessBase
    {
		private List<HIS_TRANSACTION_DISCOUNT> recentHisTransactionDiscounts = new List<HIS_TRANSACTION_DISCOUNT>();
		
        internal HisTransactionDiscountCreate()
            : base()
        {

        }

        internal HisTransactionDiscountCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_TRANSACTION_DISCOUNT data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisTransactionDiscountCheck checker = new HisTransactionDiscountCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                valid = valid && checker.ExistsCode(data.TRANSACTION_DISCOUNT_CODE, null);
                if (valid)
                {
					if (!DAOWorker.HisTransactionDiscountDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisTransactionDiscount_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisTransactionDiscount that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisTransactionDiscounts.Add(data);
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
            if (IsNotNullOrEmpty(this.recentHisTransactionDiscounts))
            {
                if (!DAOWorker.HisTransactionDiscountDAO.TruncateList(this.recentHisTransactionDiscounts))
                {
                    LogSystem.Warn("Rollback du lieu HisTransactionDiscount that bai, can kiem tra lai." + LogUtil.TraceData("recentHisTransactionDiscounts", this.recentHisTransactionDiscounts));
                }
				this.recentHisTransactionDiscounts = null;
            }
        }
    }
}
