using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisHeinPatientType
{
    partial class HisHeinPatientTypeUpdate : BusinessBase
    {
		private List<HIS_HEIN_PATIENT_TYPE> beforeUpdateHisHeinPatientTypes = new List<HIS_HEIN_PATIENT_TYPE>();
		
        internal HisHeinPatientTypeUpdate()
            : base()
        {

        }

        internal HisHeinPatientTypeUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_HEIN_PATIENT_TYPE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisHeinPatientTypeCheck checker = new HisHeinPatientTypeCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_HEIN_PATIENT_TYPE raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.HEIN_PATIENT_TYPE_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisHeinPatientTypeDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisHeinPatientType_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisHeinPatientType that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisHeinPatientTypes.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_HEIN_PATIENT_TYPE> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisHeinPatientTypeCheck checker = new HisHeinPatientTypeCheck(param);
                List<HIS_HEIN_PATIENT_TYPE> listRaw = new List<HIS_HEIN_PATIENT_TYPE>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.HEIN_PATIENT_TYPE_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisHeinPatientTypeDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisHeinPatientType_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisHeinPatientType that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisHeinPatientTypes.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisHeinPatientTypes))
            {
                if (!DAOWorker.HisHeinPatientTypeDAO.UpdateList(this.beforeUpdateHisHeinPatientTypes))
                {
                    LogSystem.Warn("Rollback du lieu HisHeinPatientType that bai, can kiem tra lai." + LogUtil.TraceData("HisHeinPatientTypes", this.beforeUpdateHisHeinPatientTypes));
                }
				this.beforeUpdateHisHeinPatientTypes = null;
            }
        }
    }
}
