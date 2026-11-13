using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisFundAllocationDt
{
    partial class HisFundAllocationDtCreate : BusinessBase
    {
		private List<HIS_FUND_ALLOCATION_DT> recentHisFundAllocationDts = new List<HIS_FUND_ALLOCATION_DT>();
		
        internal HisFundAllocationDtCreate()
            : base()
        {

        }

        internal HisFundAllocationDtCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_FUND_ALLOCATION_DT data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisFundAllocationDtCheck checker = new HisFundAllocationDtCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisFundAllocationDtDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisFundAllocationDt_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisFundAllocationDt that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisFundAllocationDts.Add(data);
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
		
		internal bool CreateList(List<HIS_FUND_ALLOCATION_DT> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisFundAllocationDtCheck checker = new HisFundAllocationDtCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisFundAllocationDtDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisFundAllocationDt_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisFundAllocationDt that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisFundAllocationDts.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisFundAllocationDts))
            {
                if (!DAOWorker.HisFundAllocationDtDAO.TruncateList(this.recentHisFundAllocationDts))
                {
                    LogSystem.Warn("Rollback du lieu HisFundAllocationDt that bai, can kiem tra lai." + LogUtil.TraceData("recentHisFundAllocationDts", this.recentHisFundAllocationDts));
                }
				this.recentHisFundAllocationDts = null;
            }
        }
    }
}
