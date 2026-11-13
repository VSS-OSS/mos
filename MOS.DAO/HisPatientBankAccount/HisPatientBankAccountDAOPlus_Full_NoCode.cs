using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisPatientBankAccount
{
    public partial class HisPatientBankAccountDAO : EntityBase
    {
        public List<V_HIS_PATIENT_BANK_ACCOUNT> GetView(HisPatientBankAccountSO search, CommonParam param)
        {
            List<V_HIS_PATIENT_BANK_ACCOUNT> result = new List<V_HIS_PATIENT_BANK_ACCOUNT>();
            try
            {
                result = GetWorker.GetView(search, param);
            }
            catch (Exception ex)
            {
                param.HasException = true;
                Inventec.Common.Logging.LogSystem.Error(ex);
                result.Clear();
            }
            return result;
        }

        public V_HIS_PATIENT_BANK_ACCOUNT GetViewById(long id, HisPatientBankAccountSO search)
        {
            V_HIS_PATIENT_BANK_ACCOUNT result = null;

            try
            {
                result = GetWorker.GetViewById(id, search);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }

            return result;
        }
    }
}
