using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisPreparationsBlood
{
    partial class HisPreparationsBloodUpdate : BusinessBase
    {
		private List<HIS_PREPARATIONS_BLOOD> beforeUpdateHisPreparationsBloods = new List<HIS_PREPARATIONS_BLOOD>();
		
        internal HisPreparationsBloodUpdate()
            : base()
        {

        }

        internal HisPreparationsBloodUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_PREPARATIONS_BLOOD data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisPreparationsBloodCheck checker = new HisPreparationsBloodCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_PREPARATIONS_BLOOD raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.PREPARATIONS_BLOOD_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisPreparationsBloodDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisPreparationsBlood_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisPreparationsBlood that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisPreparationsBloods.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_PREPARATIONS_BLOOD> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisPreparationsBloodCheck checker = new HisPreparationsBloodCheck(param);
                List<HIS_PREPARATIONS_BLOOD> listRaw = new List<HIS_PREPARATIONS_BLOOD>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.PREPARATIONS_BLOOD_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisPreparationsBloodDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisPreparationsBlood_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisPreparationsBlood that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisPreparationsBloods.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisPreparationsBloods))
            {
                if (!DAOWorker.HisPreparationsBloodDAO.UpdateList(this.beforeUpdateHisPreparationsBloods))
                {
                    LogSystem.Warn("Rollback du lieu HisPreparationsBlood that bai, can kiem tra lai." + LogUtil.TraceData("HisPreparationsBloods", this.beforeUpdateHisPreparationsBloods));
                }
				this.beforeUpdateHisPreparationsBloods = null;
            }
        }
    }
}
