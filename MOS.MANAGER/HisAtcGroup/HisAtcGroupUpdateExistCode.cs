using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisAtcGroup
{
    partial class HisAtcGroupUpdate : BusinessBase
    {
		private List<HIS_ATC_GROUP> beforeUpdateHisAtcGroups = new List<HIS_ATC_GROUP>();
		
        internal HisAtcGroupUpdate()
            : base()
        {

        }

        internal HisAtcGroupUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_ATC_GROUP data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisAtcGroupCheck checker = new HisAtcGroupCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_ATC_GROUP raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.ATC_GROUP_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisAtcGroupDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisAtcGroup_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisAtcGroup that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisAtcGroups.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_ATC_GROUP> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisAtcGroupCheck checker = new HisAtcGroupCheck(param);
                List<HIS_ATC_GROUP> listRaw = new List<HIS_ATC_GROUP>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.ATC_GROUP_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisAtcGroupDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisAtcGroup_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisAtcGroup that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisAtcGroups.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisAtcGroups))
            {
                if (!DAOWorker.HisAtcGroupDAO.UpdateList(this.beforeUpdateHisAtcGroups))
                {
                    LogSystem.Warn("Rollback du lieu HisAtcGroup that bai, can kiem tra lai." + LogUtil.TraceData("HisAtcGroups", this.beforeUpdateHisAtcGroups));
                }
				this.beforeUpdateHisAtcGroups = null;
            }
        }
    }
}
