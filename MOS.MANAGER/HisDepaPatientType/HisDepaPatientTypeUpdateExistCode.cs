using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisDepaPatientType
{
    partial class HisDepaPatientTypeUpdate : BusinessBase
    {
		private List<HIS_DEPA_PATIENT_TYPE> beforeUpdateHisDepaPatientTypes = new List<HIS_DEPA_PATIENT_TYPE>();
		
        internal HisDepaPatientTypeUpdate()
            : base()
        {

        }

        internal HisDepaPatientTypeUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_DEPA_PATIENT_TYPE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisDepaPatientTypeCheck checker = new HisDepaPatientTypeCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_DEPA_PATIENT_TYPE raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.DEPA_PATIENT_TYPE_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisDepaPatientTypeDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisDepaPatientType_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisDepaPatientType that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisDepaPatientTypes.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_DEPA_PATIENT_TYPE> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisDepaPatientTypeCheck checker = new HisDepaPatientTypeCheck(param);
                List<HIS_DEPA_PATIENT_TYPE> listRaw = new List<HIS_DEPA_PATIENT_TYPE>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.DEPA_PATIENT_TYPE_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisDepaPatientTypeDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisDepaPatientType_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisDepaPatientType that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisDepaPatientTypes.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisDepaPatientTypes))
            {
                if (!DAOWorker.HisDepaPatientTypeDAO.UpdateList(this.beforeUpdateHisDepaPatientTypes))
                {
                    LogSystem.Warn("Rollback du lieu HisDepaPatientType that bai, can kiem tra lai." + LogUtil.TraceData("HisDepaPatientTypes", this.beforeUpdateHisDepaPatientTypes));
                }
				this.beforeUpdateHisDepaPatientTypes = null;
            }
        }
    }
}
