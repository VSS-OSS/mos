using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSupportRequestCmt
{
    partial class HisSupportRequestCmtCreate : BusinessBase
    {
		private List<HIS_SUPPORT_REQUEST_CMT> recentHisSupportRequestCmts = new List<HIS_SUPPORT_REQUEST_CMT>();
		
        internal HisSupportRequestCmtCreate()
            : base()
        {

        }

        internal HisSupportRequestCmtCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_SUPPORT_REQUEST_CMT data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisSupportRequestCmtCheck checker = new HisSupportRequestCmtCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisSupportRequestCmtDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSupportRequestCmt_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisSupportRequestCmt that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisSupportRequestCmts.Add(data);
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
		
		internal bool CreateList(List<HIS_SUPPORT_REQUEST_CMT> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisSupportRequestCmtCheck checker = new HisSupportRequestCmtCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisSupportRequestCmtDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSupportRequestCmt_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisSupportRequestCmt that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisSupportRequestCmts.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisSupportRequestCmts))
            {
                if (!DAOWorker.HisSupportRequestCmtDAO.TruncateList(this.recentHisSupportRequestCmts))
                {
                    LogSystem.Warn("Rollback du lieu HisSupportRequestCmt that bai, can kiem tra lai." + LogUtil.TraceData("recentHisSupportRequestCmts", this.recentHisSupportRequestCmts));
                }
				this.recentHisSupportRequestCmts = null;
            }
        }
    }
}
