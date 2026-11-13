using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisRegimenTemp
{
    partial class HisRegimenTempUpdate : BusinessBase
    {
		private List<HIS_REGIMEN_TEMP> beforeUpdateHisRegimenTemps = new List<HIS_REGIMEN_TEMP>();
		
        internal HisRegimenTempUpdate()
            : base()
        {

        }

        internal HisRegimenTempUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_REGIMEN_TEMP data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisRegimenTempCheck checker = new HisRegimenTempCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_REGIMEN_TEMP raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.REGIMEN_TEMP_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisRegimenTempDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisRegimenTemp_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisRegimenTemp that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisRegimenTemps.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_REGIMEN_TEMP> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisRegimenTempCheck checker = new HisRegimenTempCheck(param);
                List<HIS_REGIMEN_TEMP> listRaw = new List<HIS_REGIMEN_TEMP>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.REGIMEN_TEMP_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisRegimenTempDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisRegimenTemp_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisRegimenTemp that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisRegimenTemps.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisRegimenTemps))
            {
                if (!DAOWorker.HisRegimenTempDAO.UpdateList(this.beforeUpdateHisRegimenTemps))
                {
                    LogSystem.Warn("Rollback du lieu HisRegimenTemp that bai, can kiem tra lai." + LogUtil.TraceData("HisRegimenTemps", this.beforeUpdateHisRegimenTemps));
                }
				this.beforeUpdateHisRegimenTemps = null;
            }
        }
    }
}
