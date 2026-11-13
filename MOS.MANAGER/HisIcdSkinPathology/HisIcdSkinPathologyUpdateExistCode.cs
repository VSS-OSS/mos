using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisIcdSkinPathology
{
    partial class HisIcdSkinPathologyUpdate : BusinessBase
    {
		private List<HIS_ICD_SKIN_PATHOLOGY> beforeUpdateHisIcdSkinPathologys = new List<HIS_ICD_SKIN_PATHOLOGY>();
		
        internal HisIcdSkinPathologyUpdate()
            : base()
        {

        }

        internal HisIcdSkinPathologyUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_ICD_SKIN_PATHOLOGY data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisIcdSkinPathologyCheck checker = new HisIcdSkinPathologyCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_ICD_SKIN_PATHOLOGY raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.ICD_SKIN_PATHOLOGY_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisIcdSkinPathologyDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisIcdSkinPathology_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisIcdSkinPathology that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisIcdSkinPathologys.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_ICD_SKIN_PATHOLOGY> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisIcdSkinPathologyCheck checker = new HisIcdSkinPathologyCheck(param);
                List<HIS_ICD_SKIN_PATHOLOGY> listRaw = new List<HIS_ICD_SKIN_PATHOLOGY>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.ICD_SKIN_PATHOLOGY_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisIcdSkinPathologyDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisIcdSkinPathology_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisIcdSkinPathology that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisIcdSkinPathologys.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisIcdSkinPathologys))
            {
                if (!DAOWorker.HisIcdSkinPathologyDAO.UpdateList(this.beforeUpdateHisIcdSkinPathologys))
                {
                    LogSystem.Warn("Rollback du lieu HisIcdSkinPathology that bai, can kiem tra lai." + LogUtil.TraceData("HisIcdSkinPathologys", this.beforeUpdateHisIcdSkinPathologys));
                }
				this.beforeUpdateHisIcdSkinPathologys = null;
            }
        }
    }
}
