using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisFundAllocation
{
    partial class HisFundAllocationCreate : BusinessBase
    {
		private List<HIS_FUND_ALLOCATION> recentHisFundAllocations = new List<HIS_FUND_ALLOCATION>();
		
        internal HisFundAllocationCreate()
            : base()
        {

        }

        internal HisFundAllocationCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_FUND_ALLOCATION data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisFundAllocationCheck checker = new HisFundAllocationCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisFundAllocationDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisFundAllocation_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisFundAllocation that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisFundAllocations.Add(data);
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
		
		internal bool CreateList(List<HIS_FUND_ALLOCATION> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisFundAllocationCheck checker = new HisFundAllocationCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisFundAllocationDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisFundAllocation_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisFundAllocation that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisFundAllocations.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisFundAllocations))
            {
                if (!DAOWorker.HisFundAllocationDAO.TruncateList(this.recentHisFundAllocations))
                {
                    LogSystem.Warn("Rollback du lieu HisFundAllocation that bai, can kiem tra lai." + LogUtil.TraceData("recentHisFundAllocations", this.recentHisFundAllocations));
                }
				this.recentHisFundAllocations = null;
            }
        }
    }
}
