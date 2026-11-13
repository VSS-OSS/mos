using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisTransactionDiscount
{
    partial class HisTransactionDiscountUpdate : BusinessBase
    {
		private List<HIS_TRANSACTION_DISCOUNT> beforeUpdateHisTransactionDiscounts = new List<HIS_TRANSACTION_DISCOUNT>();
		
        internal HisTransactionDiscountUpdate()
            : base()
        {

        }

        internal HisTransactionDiscountUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_TRANSACTION_DISCOUNT data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisTransactionDiscountCheck checker = new HisTransactionDiscountCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_TRANSACTION_DISCOUNT raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.TRANSACTION_DISCOUNT_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisTransactionDiscountDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisTransactionDiscount_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisTransactionDiscount that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisTransactionDiscounts.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_TRANSACTION_DISCOUNT> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisTransactionDiscountCheck checker = new HisTransactionDiscountCheck(param);
                List<HIS_TRANSACTION_DISCOUNT> listRaw = new List<HIS_TRANSACTION_DISCOUNT>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.TRANSACTION_DISCOUNT_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisTransactionDiscountDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisTransactionDiscount_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisTransactionDiscount that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisTransactionDiscounts.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisTransactionDiscounts))
            {
                if (!DAOWorker.HisTransactionDiscountDAO.UpdateList(this.beforeUpdateHisTransactionDiscounts))
                {
                    LogSystem.Warn("Rollback du lieu HisTransactionDiscount that bai, can kiem tra lai." + LogUtil.TraceData("HisTransactionDiscounts", this.beforeUpdateHisTransactionDiscounts));
                }
				this.beforeUpdateHisTransactionDiscounts = null;
            }
        }
    }
}
