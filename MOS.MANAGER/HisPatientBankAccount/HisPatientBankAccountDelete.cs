using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisTransaction;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisPatientBankAccount
{
    partial class HisPatientBankAccountDelete : BusinessBase
    {
        internal HisPatientBankAccountDelete()
            : base()
        {

        }

        internal HisPatientBankAccountDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_PATIENT_BANK_ACCOUNT data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisPatientBankAccountCheck checker = new HisPatientBankAccountCheck(param);

                valid = valid && IsNotNull(data);
                HIS_PATIENT_BANK_ACCOUNT raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.CheckTransactioConstraint(data.ID);
                if (valid)
                {
                    result = DAOWorker.HisPatientBankAccountDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_PATIENT_BANK_ACCOUNT> listData)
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
                if (valid)
                {
                    result = DAOWorker.HisPatientBankAccountDAO.DeleteList(listData);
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
    }
}
