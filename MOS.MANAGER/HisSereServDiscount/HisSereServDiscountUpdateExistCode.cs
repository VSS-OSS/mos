using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisSereServDiscount
{
    partial class HisSereServDiscountUpdate : BusinessBase
    {
		private List<HIS_SERE_SERV_DISCOUNT> beforeUpdateHisSereServDiscounts = new List<HIS_SERE_SERV_DISCOUNT>();
		
        internal HisSereServDiscountUpdate()
            : base()
        {

        }

        internal HisSereServDiscountUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_SERE_SERV_DISCOUNT data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisSereServDiscountCheck checker = new HisSereServDiscountCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_SERE_SERV_DISCOUNT raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.SERE_SERV_DISCOUNT_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisSereServDiscountDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSereServDiscount_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisSereServDiscount that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisSereServDiscounts.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_SERE_SERV_DISCOUNT> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisSereServDiscountCheck checker = new HisSereServDiscountCheck(param);
                List<HIS_SERE_SERV_DISCOUNT> listRaw = new List<HIS_SERE_SERV_DISCOUNT>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.SERE_SERV_DISCOUNT_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisSereServDiscountDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSereServDiscount_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisSereServDiscount that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisSereServDiscounts.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisSereServDiscounts))
            {
                if (!DAOWorker.HisSereServDiscountDAO.UpdateList(this.beforeUpdateHisSereServDiscounts))
                {
                    LogSystem.Warn("Rollback du lieu HisSereServDiscount that bai, can kiem tra lai." + LogUtil.TraceData("HisSereServDiscounts", this.beforeUpdateHisSereServDiscounts));
                }
				this.beforeUpdateHisSereServDiscounts = null;
            }
        }
    }
}
