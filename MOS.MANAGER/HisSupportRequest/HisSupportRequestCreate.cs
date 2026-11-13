using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSupportRequest
{
    partial class HisSupportRequestCreate : BusinessBase
    {
		private List<HIS_SUPPORT_REQUEST> recentHisSupportRequests = new List<HIS_SUPPORT_REQUEST>();
		
        internal HisSupportRequestCreate()
            : base()
        {

        }

        internal HisSupportRequestCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_SUPPORT_REQUEST data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisSupportRequestCheck checker = new HisSupportRequestCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisSupportRequestDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSupportRequest_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisSupportRequest that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisSupportRequests.Add(data);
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
		
		internal bool CreateList(List<HIS_SUPPORT_REQUEST> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisSupportRequestCheck checker = new HisSupportRequestCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisSupportRequestDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSupportRequest_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisSupportRequest that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisSupportRequests.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisSupportRequests))
            {
                if (!DAOWorker.HisSupportRequestDAO.TruncateList(this.recentHisSupportRequests))
                {
                    LogSystem.Warn("Rollback du lieu HisSupportRequest that bai, can kiem tra lai." + LogUtil.TraceData("recentHisSupportRequests", this.recentHisSupportRequests));
                }
				this.recentHisSupportRequests = null;
            }
        }
    }
}
