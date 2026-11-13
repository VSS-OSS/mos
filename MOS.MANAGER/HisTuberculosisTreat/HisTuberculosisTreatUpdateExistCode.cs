using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisTuberculosisTreat
{
    partial class HisTuberculosisTreatUpdate : BusinessBase
    {
		private List<HIS_TUBERCULOSIS_TREAT> beforeUpdateHisTuberculosisTreats = new List<HIS_TUBERCULOSIS_TREAT>();
		
        internal HisTuberculosisTreatUpdate()
            : base()
        {

        }

        internal HisTuberculosisTreatUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_TUBERCULOSIS_TREAT data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisTuberculosisTreatCheck checker = new HisTuberculosisTreatCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_TUBERCULOSIS_TREAT raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.TUBERCULOSIS_TREAT_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisTuberculosisTreatDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisTuberculosisTreat_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisTuberculosisTreat that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisTuberculosisTreats.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_TUBERCULOSIS_TREAT> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisTuberculosisTreatCheck checker = new HisTuberculosisTreatCheck(param);
                List<HIS_TUBERCULOSIS_TREAT> listRaw = new List<HIS_TUBERCULOSIS_TREAT>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.TUBERCULOSIS_TREAT_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisTuberculosisTreatDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisTuberculosisTreat_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisTuberculosisTreat that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisTuberculosisTreats.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisTuberculosisTreats))
            {
                if (!DAOWorker.HisTuberculosisTreatDAO.UpdateList(this.beforeUpdateHisTuberculosisTreats))
                {
                    LogSystem.Warn("Rollback du lieu HisTuberculosisTreat that bai, can kiem tra lai." + LogUtil.TraceData("HisTuberculosisTreats", this.beforeUpdateHisTuberculosisTreats));
                }
				this.beforeUpdateHisTuberculosisTreats = null;
            }
        }
    }
}
