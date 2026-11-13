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
        internal V_HIS_PATIENT_BANK_ACCOUNT GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisPatientBankAccountViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_PATIENT_BANK_ACCOUNT GetViewByCode(string code, HisPatientBankAccountViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisPatientBankAccountDAO.GetViewByCode(code, filter.Query());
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
