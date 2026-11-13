using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSeseBillRepay
{
    partial class HisSeseBillRepayCreate : BusinessBase
    {
		private List<HIS_SESE_BILL_REPAY> recentHisSeseBillRepays = new List<HIS_SESE_BILL_REPAY>();
		
        internal HisSeseBillRepayCreate()
            : base()
        {

        }

        internal HisSeseBillRepayCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_SESE_BILL_REPAY data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisSeseBillRepayCheck checker = new HisSeseBillRepayCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisSeseBillRepayDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSeseBillRepay_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisSeseBillRepay that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisSeseBillRepays.Add(data);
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
		
		internal bool CreateList(List<HIS_SESE_BILL_REPAY> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisSeseBillRepayCheck checker = new HisSeseBillRepayCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisSeseBillRepayDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSeseBillRepay_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisSeseBillRepay that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisSeseBillRepays.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisSeseBillRepays))
            {
                if (!new HisSeseBillRepayTruncate(param).TruncateList(this.recentHisSeseBillRepays))
                {
                    LogSystem.Warn("Rollback du lieu HisSeseBillRepay that bai, can kiem tra lai." + LogUtil.TraceData("recentHisSeseBillRepays", this.recentHisSeseBillRepays));
                }
            }
        }
    }
}
