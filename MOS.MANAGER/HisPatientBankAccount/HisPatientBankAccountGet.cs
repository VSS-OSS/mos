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
        internal HisPatientBankAccountGet()
            : base()
        {

        }

        internal HisPatientBankAccountGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_PATIENT_BANK_ACCOUNT> Get(HisPatientBankAccountFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisPatientBankAccountDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_PATIENT_BANK_ACCOUNT GetById(long id)
        {
            try
            {
                return GetById(id, new HisPatientBankAccountFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_PATIENT_BANK_ACCOUNT GetById(long id, HisPatientBankAccountFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisPatientBankAccountDAO.GetById(id, filter.Query());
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
