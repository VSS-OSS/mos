using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisPatientPackageDt
{
    partial class HisPatientPackageDtUpdate : BusinessBase
    {
		private List<HIS_PATIENT_PACKAGE_DT> beforeUpdateHisPatientPackageDts = new List<HIS_PATIENT_PACKAGE_DT>();
		
        internal HisPatientPackageDtUpdate()
            : base()
        {

        }

        internal HisPatientPackageDtUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_PATIENT_PACKAGE_DT data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisPatientPackageDtCheck checker = new HisPatientPackageDtCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_PATIENT_PACKAGE_DT raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.PATIENT_PACKAGE_DT_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisPatientPackageDtDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisPatientPackageDt_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisPatientPackageDt that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisPatientPackageDts.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_PATIENT_PACKAGE_DT> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisPatientPackageDtCheck checker = new HisPatientPackageDtCheck(param);
                List<HIS_PATIENT_PACKAGE_DT> listRaw = new List<HIS_PATIENT_PACKAGE_DT>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.PATIENT_PACKAGE_DT_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisPatientPackageDtDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisPatientPackageDt_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisPatientPackageDt that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisPatientPackageDts.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisPatientPackageDts))
            {
                if (!DAOWorker.HisPatientPackageDtDAO.UpdateList(this.beforeUpdateHisPatientPackageDts))
                {
                    LogSystem.Warn("Rollback du lieu HisPatientPackageDt that bai, can kiem tra lai." + LogUtil.TraceData("HisPatientPackageDts", this.beforeUpdateHisPatientPackageDts));
                }
				this.beforeUpdateHisPatientPackageDts = null;
            }
        }
    }
}
