using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisBankOauth
{
    partial class HisBankOauthCreate : BusinessBase
    {
		private List<HIS_BANK_OAUTH> recentHisBankOauths = new List<HIS_BANK_OAUTH>();
		
        internal HisBankOauthCreate()
            : base()
        {

        }

        internal HisBankOauthCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_BANK_OAUTH data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisBankOauthCheck checker = new HisBankOauthCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisBankOauthDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisBankOauth_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisBankOauth that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisBankOauths.Add(data);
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
		
		internal bool CreateList(List<HIS_BANK_OAUTH> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisBankOauthCheck checker = new HisBankOauthCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisBankOauthDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisBankOauth_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisBankOauth that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisBankOauths.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisBankOauths))
            {
                if (!DAOWorker.HisBankOauthDAO.TruncateList(this.recentHisBankOauths))
                {
                    LogSystem.Warn("Rollback du lieu HisBankOauth that bai, can kiem tra lai." + LogUtil.TraceData("recentHisBankOauths", this.recentHisBankOauths));
                }
				this.recentHisBankOauths = null;
            }
        }
    }
}
