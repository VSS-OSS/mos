using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisBltyPreparations
{
    partial class HisBltyPreparationsUpdate : BusinessBase
    {
		private List<HIS_BLTY_PREPARATIONS> beforeUpdateHisBltyPreparationss = new List<HIS_BLTY_PREPARATIONS>();
		
        internal HisBltyPreparationsUpdate()
            : base()
        {

        }

        internal HisBltyPreparationsUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_BLTY_PREPARATIONS data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisBltyPreparationsCheck checker = new HisBltyPreparationsCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_BLTY_PREPARATIONS raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.BLTY_PREPARATIONS_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisBltyPreparationsDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisBltyPreparations_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisBltyPreparations that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisBltyPreparationss.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_BLTY_PREPARATIONS> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisBltyPreparationsCheck checker = new HisBltyPreparationsCheck(param);
                List<HIS_BLTY_PREPARATIONS> listRaw = new List<HIS_BLTY_PREPARATIONS>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.BLTY_PREPARATIONS_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisBltyPreparationsDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisBltyPreparations_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisBltyPreparations that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisBltyPreparationss.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisBltyPreparationss))
            {
                if (!DAOWorker.HisBltyPreparationsDAO.UpdateList(this.beforeUpdateHisBltyPreparationss))
                {
                    LogSystem.Warn("Rollback du lieu HisBltyPreparations that bai, can kiem tra lai." + LogUtil.TraceData("HisBltyPreparationss", this.beforeUpdateHisBltyPreparationss));
                }
				this.beforeUpdateHisBltyPreparationss = null;
            }
        }
    }
}
