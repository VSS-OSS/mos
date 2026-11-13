using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisAlertReceive
{
    partial class HisAlertReceiveUpdate : BusinessBase
    {
		private List<HIS_ALERT_RECEIVE> beforeUpdateHisAlertReceives = new List<HIS_ALERT_RECEIVE>();
		
        internal HisAlertReceiveUpdate()
            : base()
        {

        }

        internal HisAlertReceiveUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_ALERT_RECEIVE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisAlertReceiveCheck checker = new HisAlertReceiveCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_ALERT_RECEIVE raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.ALERT_RECEIVE_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisAlertReceiveDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisAlertReceive_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisAlertReceive that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisAlertReceives.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_ALERT_RECEIVE> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisAlertReceiveCheck checker = new HisAlertReceiveCheck(param);
                List<HIS_ALERT_RECEIVE> listRaw = new List<HIS_ALERT_RECEIVE>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.ALERT_RECEIVE_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisAlertReceiveDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisAlertReceive_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisAlertReceive that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisAlertReceives.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisAlertReceives))
            {
                if (!DAOWorker.HisAlertReceiveDAO.UpdateList(this.beforeUpdateHisAlertReceives))
                {
                    LogSystem.Warn("Rollback du lieu HisAlertReceive that bai, can kiem tra lai." + LogUtil.TraceData("HisAlertReceives", this.beforeUpdateHisAlertReceives));
                }
				this.beforeUpdateHisAlertReceives = null;
            }
        }
    }
}
