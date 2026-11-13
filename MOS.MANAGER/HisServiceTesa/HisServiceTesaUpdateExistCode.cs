using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisServiceTesa
{
    partial class HisServiceTesaUpdate : BusinessBase
    {
		private List<HIS_SERVICE_TESA> beforeUpdateHisServiceTesas = new List<HIS_SERVICE_TESA>();
		
        internal HisServiceTesaUpdate()
            : base()
        {

        }

        internal HisServiceTesaUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_SERVICE_TESA data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisServiceTesaCheck checker = new HisServiceTesaCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_SERVICE_TESA raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.SERVICE_TESA_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisServiceTesaDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisServiceTesa_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisServiceTesa that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisServiceTesas.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_SERVICE_TESA> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisServiceTesaCheck checker = new HisServiceTesaCheck(param);
                List<HIS_SERVICE_TESA> listRaw = new List<HIS_SERVICE_TESA>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.SERVICE_TESA_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisServiceTesaDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisServiceTesa_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisServiceTesa that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisServiceTesas.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisServiceTesas))
            {
                if (!DAOWorker.HisServiceTesaDAO.UpdateList(this.beforeUpdateHisServiceTesas))
                {
                    LogSystem.Warn("Rollback du lieu HisServiceTesa that bai, can kiem tra lai." + LogUtil.TraceData("HisServiceTesas", this.beforeUpdateHisServiceTesas));
                }
				this.beforeUpdateHisServiceTesas = null;
            }
        }
    }
}
