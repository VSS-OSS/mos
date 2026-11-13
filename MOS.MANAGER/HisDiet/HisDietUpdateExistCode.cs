using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisDiet
{
    partial class HisDietUpdate : BusinessBase
    {
		private List<HIS_DIET> beforeUpdateHisDiets = new List<HIS_DIET>();
		
        internal HisDietUpdate()
            : base()
        {

        }

        internal HisDietUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_DIET data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisDietCheck checker = new HisDietCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_DIET raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.DIET_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisDietDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisDiet_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisDiet that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisDiets.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_DIET> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisDietCheck checker = new HisDietCheck(param);
                List<HIS_DIET> listRaw = new List<HIS_DIET>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.DIET_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisDietDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisDiet_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisDiet that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisDiets.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisDiets))
            {
                if (!DAOWorker.HisDietDAO.UpdateList(this.beforeUpdateHisDiets))
                {
                    LogSystem.Warn("Rollback du lieu HisDiet that bai, can kiem tra lai." + LogUtil.TraceData("HisDiets", this.beforeUpdateHisDiets));
                }
				this.beforeUpdateHisDiets = null;
            }
        }
    }
}
