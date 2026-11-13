using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisBidForm
{
    partial class HisBidFormUpdate : BusinessBase
    {
		private List<HIS_BID_FORM> beforeUpdateHisBidForms = new List<HIS_BID_FORM>();
		
        internal HisBidFormUpdate()
            : base()
        {

        }

        internal HisBidFormUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_BID_FORM data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisBidFormCheck checker = new HisBidFormCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_BID_FORM raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.BID_FORM_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisBidFormDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisBidForm_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisBidForm that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisBidForms.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_BID_FORM> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisBidFormCheck checker = new HisBidFormCheck(param);
                List<HIS_BID_FORM> listRaw = new List<HIS_BID_FORM>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.BID_FORM_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisBidFormDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisBidForm_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisBidForm that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisBidForms.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisBidForms))
            {
                if (!DAOWorker.HisBidFormDAO.UpdateList(this.beforeUpdateHisBidForms))
                {
                    LogSystem.Warn("Rollback du lieu HisBidForm that bai, can kiem tra lai." + LogUtil.TraceData("HisBidForms", this.beforeUpdateHisBidForms));
                }
				this.beforeUpdateHisBidForms = null;
            }
        }
    }
}
