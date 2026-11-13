using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisSereServViex
{
    partial class HisSereServViexUpdate : BusinessBase
    {
		private List<HIS_SERE_SERV_VIEX> beforeUpdateHisSereServViexs = new List<HIS_SERE_SERV_VIEX>();
		
        internal HisSereServViexUpdate()
            : base()
        {

        }

        internal HisSereServViexUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_SERE_SERV_VIEX data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisSereServViexCheck checker = new HisSereServViexCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_SERE_SERV_VIEX raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.SERE_SERV_VIEX_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisSereServViexDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSereServViex_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisSereServViex that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisSereServViexs.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_SERE_SERV_VIEX> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisSereServViexCheck checker = new HisSereServViexCheck(param);
                List<HIS_SERE_SERV_VIEX> listRaw = new List<HIS_SERE_SERV_VIEX>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.SERE_SERV_VIEX_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisSereServViexDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSereServViex_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisSereServViex that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisSereServViexs.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisSereServViexs))
            {
                if (!DAOWorker.HisSereServViexDAO.UpdateList(this.beforeUpdateHisSereServViexs))
                {
                    LogSystem.Warn("Rollback du lieu HisSereServViex that bai, can kiem tra lai." + LogUtil.TraceData("HisSereServViexs", this.beforeUpdateHisSereServViexs));
                }
				this.beforeUpdateHisSereServViexs = null;
            }
        }
    }
}
