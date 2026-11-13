using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisSereNmse
{
    partial class HisSereNmseUpdate : BusinessBase
    {
		private List<HIS_SERE_NMSE> beforeUpdateHisSereNmses = new List<HIS_SERE_NMSE>();
		
        internal HisSereNmseUpdate()
            : base()
        {

        }

        internal HisSereNmseUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_SERE_NMSE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisSereNmseCheck checker = new HisSereNmseCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_SERE_NMSE raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.SERE_NMSE_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisSereNmseDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSereNmse_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisSereNmse that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisSereNmses.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_SERE_NMSE> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisSereNmseCheck checker = new HisSereNmseCheck(param);
                List<HIS_SERE_NMSE> listRaw = new List<HIS_SERE_NMSE>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.SERE_NMSE_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisSereNmseDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSereNmse_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisSereNmse that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisSereNmses.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisSereNmses))
            {
                if (!DAOWorker.HisSereNmseDAO.UpdateList(this.beforeUpdateHisSereNmses))
                {
                    LogSystem.Warn("Rollback du lieu HisSereNmse that bai, can kiem tra lai." + LogUtil.TraceData("HisSereNmses", this.beforeUpdateHisSereNmses));
                }
				this.beforeUpdateHisSereNmses = null;
            }
        }
    }
}
