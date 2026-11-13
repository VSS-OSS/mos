using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisProcessingLock
{
    partial class HisProcessingLockCreate : BusinessBase
    {
		private List<HIS_PROCESSING_LOCK> recentHisProcessingLocks = new List<HIS_PROCESSING_LOCK>();
		
        internal HisProcessingLockCreate()
            : base()
        {

        }

        internal HisProcessingLockCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_PROCESSING_LOCK data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisProcessingLockCheck checker = new HisProcessingLockCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisProcessingLockDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisProcessingLock_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisProcessingLock that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisProcessingLocks.Add(data);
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
		
		internal bool CreateList(List<HIS_PROCESSING_LOCK> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisProcessingLockCheck checker = new HisProcessingLockCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisProcessingLockDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisProcessingLock_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisProcessingLock that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisProcessingLocks.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisProcessingLocks))
            {
                if (!DAOWorker.HisProcessingLockDAO.TruncateList(this.recentHisProcessingLocks))
                {
                    LogSystem.Warn("Rollback du lieu HisProcessingLock that bai, can kiem tra lai." + LogUtil.TraceData("recentHisProcessingLocks", this.recentHisProcessingLocks));
                }
				this.recentHisProcessingLocks = null;
            }
        }
    }
}
