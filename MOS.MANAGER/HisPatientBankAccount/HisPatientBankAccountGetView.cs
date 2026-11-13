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
        internal List<V_HIS_PATIENT_BANK_ACCOUNT> GetView(HisPatientBankAccountViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisPatientBankAccountDAO.GetView(filter.Query(), param);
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
