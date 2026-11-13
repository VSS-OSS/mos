using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisKskUnderSix
{
    partial class HisKskUnderSixCreate : BusinessBase
    {
		private List<HIS_KSK_UNDER_SIX> recentHisKskUnderSixs = new List<HIS_KSK_UNDER_SIX>();
		
        internal HisKskUnderSixCreate()
            : base()
        {

        }

        internal HisKskUnderSixCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_KSK_UNDER_SIX data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisKskUnderSixCheck checker = new HisKskUnderSixCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisKskUnderSixDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisKskUnderSix_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisKskUnderSix that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisKskUnderSixs.Add(data);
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
		
		internal bool CreateList(List<HIS_KSK_UNDER_SIX> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisKskUnderSixCheck checker = new HisKskUnderSixCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisKskUnderSixDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisKskUnderSix_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisKskUnderSix that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisKskUnderSixs.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisKskUnderSixs))
            {
                if (!DAOWorker.HisKskUnderSixDAO.TruncateList(this.recentHisKskUnderSixs))
                {
                    LogSystem.Warn("Rollback du lieu HisKskUnderSix that bai, can kiem tra lai." + LogUtil.TraceData("recentHisKskUnderSixs", this.recentHisKskUnderSixs));
                }
				this.recentHisKskUnderSixs = null;
            }
        }
    }
}
