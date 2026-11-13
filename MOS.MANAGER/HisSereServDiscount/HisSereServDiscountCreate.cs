using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSereServDiscount
{
    partial class HisSereServDiscountCreate : BusinessBase
    {
		private List<HIS_SERE_SERV_DISCOUNT> recentHisSereServDiscounts = new List<HIS_SERE_SERV_DISCOUNT>();
		
        internal HisSereServDiscountCreate()
            : base()
        {

        }

        internal HisSereServDiscountCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_SERE_SERV_DISCOUNT data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisSereServDiscountCheck checker = new HisSereServDiscountCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisSereServDiscountDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSereServDiscount_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisSereServDiscount that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisSereServDiscounts.Add(data);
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
		
		internal bool CreateList(List<HIS_SERE_SERV_DISCOUNT> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisSereServDiscountCheck checker = new HisSereServDiscountCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisSereServDiscountDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSereServDiscount_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisSereServDiscount that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisSereServDiscounts.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisSereServDiscounts))
            {
                if (!DAOWorker.HisSereServDiscountDAO.TruncateList(this.recentHisSereServDiscounts))
                {
                    LogSystem.Warn("Rollback du lieu HisSereServDiscount that bai, can kiem tra lai." + LogUtil.TraceData("recentHisSereServDiscounts", this.recentHisSereServDiscounts));
                }
				this.recentHisSereServDiscounts = null;
            }
        }
    }
}
