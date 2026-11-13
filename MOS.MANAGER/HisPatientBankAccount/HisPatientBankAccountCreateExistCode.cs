using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisPatientBankAccount
{
    partial class HisPatientBankAccountCreate : BusinessBase
    {
		private List<HIS_PATIENT_BANK_ACCOUNT> recentHisPatientBankAccounts = new List<HIS_PATIENT_BANK_ACCOUNT>();
		
        internal HisPatientBankAccountCreate()
            : base()
        {

        }

        internal HisPatientBankAccountCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_PATIENT_BANK_ACCOUNT data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisPatientBankAccountCheck checker = new HisPatientBankAccountCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                valid = valid && checker.ExistsCode(data.PATIENT_BANK_ACCOUNT_CODE, null);
                if (valid)
                {
					if (!DAOWorker.HisPatientBankAccountDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisPatientBankAccount_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisPatientBankAccount that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisPatientBankAccounts.Add(data);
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
            if (IsNotNullOrEmpty(this.recentHisPatientBankAccounts))
            {
                if (!DAOWorker.HisPatientBankAccountDAO.TruncateList(this.recentHisPatientBankAccounts))
                {
                    LogSystem.Warn("Rollback du lieu HisPatientBankAccount that bai, can kiem tra lai." + LogUtil.TraceData("recentHisPatientBankAccounts", this.recentHisPatientBankAccounts));
                }
				this.recentHisPatientBankAccounts = null;
            }
        }
    }
}
