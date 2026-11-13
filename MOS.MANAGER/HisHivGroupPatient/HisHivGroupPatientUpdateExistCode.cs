using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisHivGroupPatient
{
    partial class HisHivGroupPatientUpdate : BusinessBase
    {
		private List<HIS_HIV_GROUP_PATIENT> beforeUpdateHisHivGroupPatients = new List<HIS_HIV_GROUP_PATIENT>();
		
        internal HisHivGroupPatientUpdate()
            : base()
        {

        }

        internal HisHivGroupPatientUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_HIV_GROUP_PATIENT data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisHivGroupPatientCheck checker = new HisHivGroupPatientCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_HIV_GROUP_PATIENT raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.HIV_GROUP_PATIENT_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisHivGroupPatientDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisHivGroupPatient_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisHivGroupPatient that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisHivGroupPatients.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_HIV_GROUP_PATIENT> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisHivGroupPatientCheck checker = new HisHivGroupPatientCheck(param);
                List<HIS_HIV_GROUP_PATIENT> listRaw = new List<HIS_HIV_GROUP_PATIENT>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.HIV_GROUP_PATIENT_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisHivGroupPatientDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisHivGroupPatient_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisHivGroupPatient that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisHivGroupPatients.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisHivGroupPatients))
            {
                if (!DAOWorker.HisHivGroupPatientDAO.UpdateList(this.beforeUpdateHisHivGroupPatients))
                {
                    LogSystem.Warn("Rollback du lieu HisHivGroupPatient that bai, can kiem tra lai." + LogUtil.TraceData("HisHivGroupPatients", this.beforeUpdateHisHivGroupPatients));
                }
				this.beforeUpdateHisHivGroupPatients = null;
            }
        }
    }
}
