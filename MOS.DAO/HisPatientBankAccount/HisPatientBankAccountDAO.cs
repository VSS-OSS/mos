using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisPatientBankAccount
{
    public partial class HisPatientBankAccountDAO : EntityBase
    {
        private HisPatientBankAccountCreate CreateWorker
        {
            get
            {
                return (HisPatientBankAccountCreate)Worker.Get<HisPatientBankAccountCreate>();
            }
        }
        private HisPatientBankAccountUpdate UpdateWorker
        {
            get
            {
                return (HisPatientBankAccountUpdate)Worker.Get<HisPatientBankAccountUpdate>();
            }
        }
        private HisPatientBankAccountDelete DeleteWorker
        {
            get
            {
                return (HisPatientBankAccountDelete)Worker.Get<HisPatientBankAccountDelete>();
            }
        }
        private HisPatientBankAccountTruncate TruncateWorker
        {
            get
            {
                return (HisPatientBankAccountTruncate)Worker.Get<HisPatientBankAccountTruncate>();
            }
        }
        private HisPatientBankAccountGet GetWorker
        {
            get
            {
                return (HisPatientBankAccountGet)Worker.Get<HisPatientBankAccountGet>();
            }
        }
        private HisPatientBankAccountCheck CheckWorker
        {
            get
            {
                return (HisPatientBankAccountCheck)Worker.Get<HisPatientBankAccountCheck>();
            }
        }

        public bool Create(HIS_PATIENT_BANK_ACCOUNT data)
        {
            bool result = false;
            try
            {
                result = CreateWorker.Create(data);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public bool CreateList(List<HIS_PATIENT_BANK_ACCOUNT> listData)
        {
            bool result = false;
            try
            {
                result = CreateWorker.CreateList(listData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public bool Update(HIS_PATIENT_BANK_ACCOUNT data)
        {
            bool result = false;
            try
            {
                result = UpdateWorker.Update(data);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public bool UpdateList(List<HIS_PATIENT_BANK_ACCOUNT> listData)
        {
            bool result = false;
            try
            {
                result = UpdateWorker.UpdateList(listData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public bool Delete(HIS_PATIENT_BANK_ACCOUNT data)
        {
            bool result = false;
            try
            {
                result = DeleteWorker.Delete(data);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public bool DeleteList(List<HIS_PATIENT_BANK_ACCOUNT> listData)
        {
            bool result = false;

            try
            {
                result = DeleteWorker.DeleteList(listData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public bool Truncate(HIS_PATIENT_BANK_ACCOUNT data)
        {
            bool result = false;
            try
            {
                result = TruncateWorker.Truncate(data);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public bool TruncateList(List<HIS_PATIENT_BANK_ACCOUNT> listData)
        {
            bool result = false;
            try
            {
                result = TruncateWorker.TruncateList(listData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public List<HIS_PATIENT_BANK_ACCOUNT> Get(HisPatientBankAccountSO search, CommonParam param)
        {
            List<HIS_PATIENT_BANK_ACCOUNT> result = new List<HIS_PATIENT_BANK_ACCOUNT>();
            try
            {
                result = GetWorker.Get(search, param);
            }
            catch (Exception ex)
            {
                param.HasException = true;
                Inventec.Common.Logging.LogSystem.Error(ex);
                result.Clear();
            }
            return result;
        }

        public HIS_PATIENT_BANK_ACCOUNT GetById(long id, HisPatientBankAccountSO search)
        {
            HIS_PATIENT_BANK_ACCOUNT result = null;
            try
            {
                result = GetWorker.GetById(id, search);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }

            return result;
        }

        public bool IsUnLock(long id)
        {
            try
            {
                return CheckWorker.IsUnLock(id);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                throw;
            }
        }
    }
}
