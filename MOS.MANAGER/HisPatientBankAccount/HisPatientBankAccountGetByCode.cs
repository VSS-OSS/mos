using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisPatientBankAccount
{
    partial class HisPatientBankAccountGet : BusinessBase
    {
        internal HIS_PATIENT_BANK_ACCOUNT GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisPatientBankAccountFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_PATIENT_BANK_ACCOUNT GetByCode(string code, HisPatientBankAccountFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisPatientBankAccountDAO.GetByCode(code, filter.Query());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }
    }
}
