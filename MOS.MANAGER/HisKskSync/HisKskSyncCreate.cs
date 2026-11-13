using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisKskSync
{
    partial class HisKskSyncCreate : BusinessBase
    {
		private List<HIS_KSK_SYNC> recentHisKskSyncs = new List<HIS_KSK_SYNC>();
		
        internal HisKskSyncCreate()
            : base()
        {

        }

        internal HisKskSyncCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_KSK_SYNC data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisKskSyncCheck checker = new HisKskSyncCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisKskSyncDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisKskSync_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisKskSync that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisKskSyncs.Add(data);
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
		
		internal bool CreateList(List<HIS_KSK_SYNC> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisKskSyncCheck checker = new HisKskSyncCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisKskSyncDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisKskSync_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisKskSync that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisKskSyncs.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisKskSyncs))
            {
                if (!DAOWorker.HisKskSyncDAO.TruncateList(this.recentHisKskSyncs))
                {
                    LogSystem.Warn("Rollback du lieu HisKskSync that bai, can kiem tra lai." + LogUtil.TraceData("recentHisKskSyncs", this.recentHisKskSyncs));
                }
				this.recentHisKskSyncs = null;
            }
        }
    }
}
