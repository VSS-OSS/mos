using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisLocationNode
{
    partial class HisLocationNodeUpdate : BusinessBase
    {
		private List<HIS_LOCATION_NODE> beforeUpdateHisLocationNodes = new List<HIS_LOCATION_NODE>();
		
        internal HisLocationNodeUpdate()
            : base()
        {

        }

        internal HisLocationNodeUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_LOCATION_NODE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisLocationNodeCheck checker = new HisLocationNodeCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_LOCATION_NODE raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.LOCATION_NODE_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisLocationNodeDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisLocationNode_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisLocationNode that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisLocationNodes.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_LOCATION_NODE> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisLocationNodeCheck checker = new HisLocationNodeCheck(param);
                List<HIS_LOCATION_NODE> listRaw = new List<HIS_LOCATION_NODE>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.LOCATION_NODE_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisLocationNodeDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisLocationNode_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisLocationNode that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisLocationNodes.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisLocationNodes))
            {
                if (!DAOWorker.HisLocationNodeDAO.UpdateList(this.beforeUpdateHisLocationNodes))
                {
                    LogSystem.Warn("Rollback du lieu HisLocationNode that bai, can kiem tra lai." + LogUtil.TraceData("HisLocationNodes", this.beforeUpdateHisLocationNodes));
                }
				this.beforeUpdateHisLocationNodes = null;
            }
        }
    }
}
