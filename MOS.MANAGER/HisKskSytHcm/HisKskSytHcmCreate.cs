using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisKskSytHcm
{
    partial class HisKskSytHcmCreate : BusinessBase
    {
		private List<HIS_KSK_SYT_HCM> recentHisKskSytHcms = new List<HIS_KSK_SYT_HCM>();
		
        internal HisKskSytHcmCreate()
            : base()
        {

        }

        internal HisKskSytHcmCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_KSK_SYT_HCM data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisKskSytHcmCheck checker = new HisKskSytHcmCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisKskSytHcmDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisKskSytHcm_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisKskSytHcm that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisKskSytHcms.Add(data);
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
		
		internal bool CreateList(List<HIS_KSK_SYT_HCM> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisKskSytHcmCheck checker = new HisKskSytHcmCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisKskSytHcmDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisKskSytHcm_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisKskSytHcm that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisKskSytHcms.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisKskSytHcms))
            {
                if (!DAOWorker.HisKskSytHcmDAO.TruncateList(this.recentHisKskSytHcms))
                {
                    LogSystem.Warn("Rollback du lieu HisKskSytHcm that bai, can kiem tra lai." + LogUtil.TraceData("recentHisKskSytHcms", this.recentHisKskSytHcms));
                }
				this.recentHisKskSytHcms = null;
            }
        }
    }
}
