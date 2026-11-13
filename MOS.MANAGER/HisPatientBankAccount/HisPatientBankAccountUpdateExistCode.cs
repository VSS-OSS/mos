using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisPatientBankAccount
{
    partial class HisPatientBankAccountUpdate : BusinessBase
    {
		private List<HIS_PATIENT_BANK_ACCOUNT> beforeUpdateHisPatientBankAccounts = new List<HIS_PATIENT_BANK_ACCOUNT>();
		
        internal HisPatientBankAccountUpdate()
            : base()
        {

        }

        internal HisPatientBankAccountUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_PATIENT_BANK_ACCOUNT data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisPatientBankAccountCheck checker = new HisPatientBankAccountCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_PATIENT_BANK_ACCOUNT raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.PATIENT_BANK_ACCOUNT_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisPatientBankAccountDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisPatientBankAccount_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisPatientBankAccount that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisPatientBankAccounts.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_PATIENT_BANK_ACCOUNT> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisPatientBankAccountCheck checker = new HisPatientBankAccountCheck(param);
                List<HIS_PATIENT_BANK_ACCOUNT> listRaw = new List<HIS_PATIENT_BANK_ACCOUNT>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.PATIENT_BANK_ACCOUNT_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisPatientBankAccountDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisPatientBankAccount_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisPatientBankAccount that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisPatientBankAccounts.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisPatientBankAccounts))
            {
                if (!DAOWorker.HisPatientBankAccountDAO.UpdateList(this.beforeUpdateHisPatientBankAccounts))
                {
                    LogSystem.Warn("Rollback du lieu HisPatientBankAccount that bai, can kiem tra lai." + LogUtil.TraceData("HisPatientBankAccounts", this.beforeUpdateHisPatientBankAccounts));
                }
				this.beforeUpdateHisPatientBankAccounts = null;
            }
        }
    }
}
