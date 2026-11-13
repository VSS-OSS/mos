using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisMimsPatientProfile
{
    public partial class HisMimsPatientProfileDAO : EntityBase
    {
        private HisMimsPatientProfileCreate CreateWorker
        {
            get
            {
                return (HisMimsPatientProfileCreate)Worker.Get<HisMimsPatientProfileCreate>();
            }
        }
        private HisMimsPatientProfileUpdate UpdateWorker
        {
            get
            {
                return (HisMimsPatientProfileUpdate)Worker.Get<HisMimsPatientProfileUpdate>();
            }
        }
        private HisMimsPatientProfileDelete DeleteWorker
        {
            get
            {
                return (HisMimsPatientProfileDelete)Worker.Get<HisMimsPatientProfileDelete>();
            }
        }
        private HisMimsPatientProfileTruncate TruncateWorker
        {
            get
            {
                return (HisMimsPatientProfileTruncate)Worker.Get<HisMimsPatientProfileTruncate>();
            }
        }
        private HisMimsPatientProfileGet GetWorker
        {
            get
            {
                return (HisMimsPatientProfileGet)Worker.Get<HisMimsPatientProfileGet>();
            }
        }
        private HisMimsPatientProfileCheck CheckWorker
        {
            get
            {
                return (HisMimsPatientProfileCheck)Worker.Get<HisMimsPatientProfileCheck>();
            }
        }

        public bool Create(HIS_MIMS_PATIENT_PROFILE data)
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

        public bool CreateList(List<HIS_MIMS_PATIENT_PROFILE> listData)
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

        public bool Update(HIS_MIMS_PATIENT_PROFILE data)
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

        public bool UpdateList(List<HIS_MIMS_PATIENT_PROFILE> listData)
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

        public bool Delete(HIS_MIMS_PATIENT_PROFILE data)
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

        public bool DeleteList(List<HIS_MIMS_PATIENT_PROFILE> listData)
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

        public bool Truncate(HIS_MIMS_PATIENT_PROFILE data)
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

        public bool TruncateList(List<HIS_MIMS_PATIENT_PROFILE> listData)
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

        public List<HIS_MIMS_PATIENT_PROFILE> Get(HisMimsPatientProfileSO search, CommonParam param)
        {
            List<HIS_MIMS_PATIENT_PROFILE> result = new List<HIS_MIMS_PATIENT_PROFILE>();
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

        public HIS_MIMS_PATIENT_PROFILE GetById(long id, HisMimsPatientProfileSO search)
        {
            HIS_MIMS_PATIENT_PROFILE result = null;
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
