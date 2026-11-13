using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisSupportRequestFile
{
    partial class HisSupportRequestFileUpdate : BusinessBase
    {
		private List<HIS_SUPPORT_REQUEST_FILE> beforeUpdateHisSupportRequestFiles = new List<HIS_SUPPORT_REQUEST_FILE>();
		
        internal HisSupportRequestFileUpdate()
            : base()
        {

        }

        internal HisSupportRequestFileUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_SUPPORT_REQUEST_FILE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisSupportRequestFileCheck checker = new HisSupportRequestFileCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_SUPPORT_REQUEST_FILE raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {                    
					if (!DAOWorker.HisSupportRequestFileDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSupportRequestFile_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisSupportRequestFile that bai." + LogUtil.TraceData("data", data));
                    }
					this.beforeUpdateHisSupportRequestFiles.Add(raw);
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

        internal bool UpdateList(List<HIS_SUPPORT_REQUEST_FILE> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisSupportRequestFileCheck checker = new HisSupportRequestFileCheck(param);
                List<HIS_SUPPORT_REQUEST_FILE> listRaw = new List<HIS_SUPPORT_REQUEST_FILE>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
					if (!DAOWorker.HisSupportRequestFileDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSupportRequestFile_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisSupportRequestFile that bai." + LogUtil.TraceData("listData", listData));
                    }
					
					this.beforeUpdateHisSupportRequestFiles.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisSupportRequestFiles))
            {
                if (!DAOWorker.HisSupportRequestFileDAO.UpdateList(this.beforeUpdateHisSupportRequestFiles))
                {
                    LogSystem.Warn("Rollback du lieu HisSupportRequestFile that bai, can kiem tra lai." + LogUtil.TraceData("HisSupportRequestFiles", this.beforeUpdateHisSupportRequestFiles));
                }
				this.beforeUpdateHisSupportRequestFiles = null;
            }
        }
    }
}
