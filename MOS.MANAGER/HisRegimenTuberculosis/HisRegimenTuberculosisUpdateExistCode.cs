using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisRegimenTuberculosis
{
    partial class HisRegimenTuberculosisUpdate : BusinessBase
    {
		private List<HIS_REGIMEN_TUBERCULOSIS> beforeUpdateHisRegimenTuberculosiss = new List<HIS_REGIMEN_TUBERCULOSIS>();
		
        internal HisRegimenTuberculosisUpdate()
            : base()
        {

        }

        internal HisRegimenTuberculosisUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_REGIMEN_TUBERCULOSIS data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisRegimenTuberculosisCheck checker = new HisRegimenTuberculosisCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_REGIMEN_TUBERCULOSIS raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.REGIMEN_TUBERCULOSIS_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisRegimenTuberculosisDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisRegimenTuberculosis_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisRegimenTuberculosis that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisRegimenTuberculosiss.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_REGIMEN_TUBERCULOSIS> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisRegimenTuberculosisCheck checker = new HisRegimenTuberculosisCheck(param);
                List<HIS_REGIMEN_TUBERCULOSIS> listRaw = new List<HIS_REGIMEN_TUBERCULOSIS>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.REGIMEN_TUBERCULOSIS_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisRegimenTuberculosisDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisRegimenTuberculosis_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisRegimenTuberculosis that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisRegimenTuberculosiss.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisRegimenTuberculosiss))
            {
                if (!DAOWorker.HisRegimenTuberculosisDAO.UpdateList(this.beforeUpdateHisRegimenTuberculosiss))
                {
                    LogSystem.Warn("Rollback du lieu HisRegimenTuberculosis that bai, can kiem tra lai." + LogUtil.TraceData("HisRegimenTuberculosiss", this.beforeUpdateHisRegimenTuberculosiss));
                }
				this.beforeUpdateHisRegimenTuberculosiss = null;
            }
        }
    }
}
