using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisCareLevel
{
    partial class HisCareLevelUpdate : BusinessBase
    {
		private List<HIS_CARE_LEVEL> beforeUpdateHisCareLevels = new List<HIS_CARE_LEVEL>();
		
        internal HisCareLevelUpdate()
            : base()
        {

        }

        internal HisCareLevelUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_CARE_LEVEL data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisCareLevelCheck checker = new HisCareLevelCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_CARE_LEVEL raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.CARE_LEVEL_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisCareLevelDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisCareLevel_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisCareLevel that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisCareLevels.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_CARE_LEVEL> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisCareLevelCheck checker = new HisCareLevelCheck(param);
                List<HIS_CARE_LEVEL> listRaw = new List<HIS_CARE_LEVEL>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.CARE_LEVEL_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisCareLevelDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisCareLevel_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisCareLevel that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisCareLevels.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisCareLevels))
            {
                if (!DAOWorker.HisCareLevelDAO.UpdateList(this.beforeUpdateHisCareLevels))
                {
                    LogSystem.Warn("Rollback du lieu HisCareLevel that bai, can kiem tra lai." + LogUtil.TraceData("HisCareLevels", this.beforeUpdateHisCareLevels));
                }
				this.beforeUpdateHisCareLevels = null;
            }
        }
    }
}
