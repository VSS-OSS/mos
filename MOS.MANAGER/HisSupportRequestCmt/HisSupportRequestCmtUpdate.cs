using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisSupportRequestCmt
{
    partial class HisSupportRequestCmtUpdate : BusinessBase
    {
		private List<HIS_SUPPORT_REQUEST_CMT> beforeUpdateHisSupportRequestCmts = new List<HIS_SUPPORT_REQUEST_CMT>();
		
        internal HisSupportRequestCmtUpdate()
            : base()
        {

        }

        internal HisSupportRequestCmtUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_SUPPORT_REQUEST_CMT data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisSupportRequestCmtCheck checker = new HisSupportRequestCmtCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_SUPPORT_REQUEST_CMT raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {                    
					if (!DAOWorker.HisSupportRequestCmtDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSupportRequestCmt_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisSupportRequestCmt that bai." + LogUtil.TraceData("data", data));
                    }
					this.beforeUpdateHisSupportRequestCmts.Add(raw);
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

        internal bool UpdateList(List<HIS_SUPPORT_REQUEST_CMT> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisSupportRequestCmtCheck checker = new HisSupportRequestCmtCheck(param);
                List<HIS_SUPPORT_REQUEST_CMT> listRaw = new List<HIS_SUPPORT_REQUEST_CMT>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
					if (!DAOWorker.HisSupportRequestCmtDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSupportRequestCmt_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisSupportRequestCmt that bai." + LogUtil.TraceData("listData", listData));
                    }
					
					this.beforeUpdateHisSupportRequestCmts.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisSupportRequestCmts))
            {
                if (!DAOWorker.HisSupportRequestCmtDAO.UpdateList(this.beforeUpdateHisSupportRequestCmts))
                {
                    LogSystem.Warn("Rollback du lieu HisSupportRequestCmt that bai, can kiem tra lai." + LogUtil.TraceData("HisSupportRequestCmts", this.beforeUpdateHisSupportRequestCmts));
                }
				this.beforeUpdateHisSupportRequestCmts = null;
            }
        }
    }
}
