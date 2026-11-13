using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisDepaPatientType
{
    public partial class HisDepaPatientTypeDAO : EntityBase
    {
        private HisDepaPatientTypeCreate CreateWorker
        {
            get
            {
                return (HisDepaPatientTypeCreate)Worker.Get<HisDepaPatientTypeCreate>();
            }
        }
        private HisDepaPatientTypeUpdate UpdateWorker
        {
            get
            {
                return (HisDepaPatientTypeUpdate)Worker.Get<HisDepaPatientTypeUpdate>();
            }
        }
        private HisDepaPatientTypeDelete DeleteWorker
        {
            get
            {
                return (HisDepaPatientTypeDelete)Worker.Get<HisDepaPatientTypeDelete>();
            }
        }
        private HisDepaPatientTypeTruncate TruncateWorker
        {
            get
            {
                return (HisDepaPatientTypeTruncate)Worker.Get<HisDepaPatientTypeTruncate>();
            }
        }
        private HisDepaPatientTypeGet GetWorker
        {
            get
            {
                return (HisDepaPatientTypeGet)Worker.Get<HisDepaPatientTypeGet>();
            }
        }
        private HisDepaPatientTypeCheck CheckWorker
        {
            get
            {
                return (HisDepaPatientTypeCheck)Worker.Get<HisDepaPatientTypeCheck>();
            }
        }

        public bool Create(HIS_DEPA_PATIENT_TYPE data)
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

        public bool CreateList(List<HIS_DEPA_PATIENT_TYPE> listData)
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

        public bool Update(HIS_DEPA_PATIENT_TYPE data)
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

        public bool UpdateList(List<HIS_DEPA_PATIENT_TYPE> listData)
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

        public bool Delete(HIS_DEPA_PATIENT_TYPE data)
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

        public bool DeleteList(List<HIS_DEPA_PATIENT_TYPE> listData)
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

        public bool Truncate(HIS_DEPA_PATIENT_TYPE data)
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

        public bool TruncateList(List<HIS_DEPA_PATIENT_TYPE> listData)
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

        public List<HIS_DEPA_PATIENT_TYPE> Get(HisDepaPatientTypeSO search, CommonParam param)
        {
            List<HIS_DEPA_PATIENT_TYPE> result = new List<HIS_DEPA_PATIENT_TYPE>();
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

        public HIS_DEPA_PATIENT_TYPE GetById(long id, HisDepaPatientTypeSO search)
        {
            HIS_DEPA_PATIENT_TYPE result = null;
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
