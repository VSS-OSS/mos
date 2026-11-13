using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisServiceDefaultPaty
{
    partial class HisServiceDefaultPatyUpdate : BusinessBase
    {
		private List<HIS_SERVICE_DEFAULT_PATY> beforeUpdateHisServiceDefaultPatys = new List<HIS_SERVICE_DEFAULT_PATY>();
		
        internal HisServiceDefaultPatyUpdate()
            : base()
        {

        }

        internal HisServiceDefaultPatyUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_SERVICE_DEFAULT_PATY data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisServiceDefaultPatyCheck checker = new HisServiceDefaultPatyCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_SERVICE_DEFAULT_PATY raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.SERVICE_DEFAULT_PATY_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisServiceDefaultPatyDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisServiceDefaultPaty_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisServiceDefaultPaty that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisServiceDefaultPatys.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_SERVICE_DEFAULT_PATY> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisServiceDefaultPatyCheck checker = new HisServiceDefaultPatyCheck(param);
                List<HIS_SERVICE_DEFAULT_PATY> listRaw = new List<HIS_SERVICE_DEFAULT_PATY>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.SERVICE_DEFAULT_PATY_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisServiceDefaultPatyDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisServiceDefaultPaty_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisServiceDefaultPaty that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisServiceDefaultPatys.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisServiceDefaultPatys))
            {
                if (!DAOWorker.HisServiceDefaultPatyDAO.UpdateList(this.beforeUpdateHisServiceDefaultPatys))
                {
                    LogSystem.Warn("Rollback du lieu HisServiceDefaultPaty that bai, can kiem tra lai." + LogUtil.TraceData("HisServiceDefaultPatys", this.beforeUpdateHisServiceDefaultPatys));
                }
				this.beforeUpdateHisServiceDefaultPatys = null;
            }
        }
    }
}
