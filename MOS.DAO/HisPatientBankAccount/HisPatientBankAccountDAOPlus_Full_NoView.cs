using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisPatientBankAccount
{
    public partial class HisPatientBankAccountDAO : EntityBase
    {
        public HIS_PATIENT_BANK_ACCOUNT GetByCode(string code, HisPatientBankAccountSO search)
        {
            HIS_PATIENT_BANK_ACCOUNT result = null;

            try
            {
                result = GetWorker.GetByCode(code, search);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }

            return result;
        }

        public Dictionary<string, HIS_PATIENT_BANK_ACCOUNT> GetDicByCode(HisPatientBankAccountSO search, CommonParam param)
        {
            Dictionary<string, HIS_PATIENT_BANK_ACCOUNT> result = new Dictionary<string, HIS_PATIENT_BANK_ACCOUNT>();
            try
            {
                result = GetWorker.GetDicByCode(search, param);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result.Clear();
            }

            return result;
        }

        public bool ExistsCode(string code, long? id)
        {

            try
            {
                return CheckWorker.ExistsCode(code, id);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                throw;
            }
        }
    }
}
