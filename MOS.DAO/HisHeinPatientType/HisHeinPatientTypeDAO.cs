using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisHeinPatientType
{
    public partial class HisHeinPatientTypeDAO : EntityBase
    {
        private HisHeinPatientTypeCreate CreateWorker
        {
            get
            {
                return (HisHeinPatientTypeCreate)Worker.Get<HisHeinPatientTypeCreate>();
            }
        }
        private HisHeinPatientTypeUpdate UpdateWorker
        {
            get
            {
                return (HisHeinPatientTypeUpdate)Worker.Get<HisHeinPatientTypeUpdate>();
            }
        }
        private HisHeinPatientTypeDelete DeleteWorker
        {
            get
            {
                return (HisHeinPatientTypeDelete)Worker.Get<HisHeinPatientTypeDelete>();
            }
        }
        private HisHeinPatientTypeTruncate TruncateWorker
        {
            get
            {
                return (HisHeinPatientTypeTruncate)Worker.Get<HisHeinPatientTypeTruncate>();
            }
        }
        private HisHeinPatientTypeGet GetWorker
        {
            get
            {
                return (HisHeinPatientTypeGet)Worker.Get<HisHeinPatientTypeGet>();
            }
        }
        private HisHeinPatientTypeCheck CheckWorker
        {
            get
            {
                return (HisHeinPatientTypeCheck)Worker.Get<HisHeinPatientTypeCheck>();
            }
        }

        public bool Create(HIS_HEIN_PATIENT_TYPE data)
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

        public bool CreateList(List<HIS_HEIN_PATIENT_TYPE> listData)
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

        public bool Update(HIS_HEIN_PATIENT_TYPE data)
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

        public bool UpdateList(List<HIS_HEIN_PATIENT_TYPE> listData)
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

        public bool Delete(HIS_HEIN_PATIENT_TYPE data)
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

        public bool DeleteList(List<HIS_HEIN_PATIENT_TYPE> listData)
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

        public bool Truncate(HIS_HEIN_PATIENT_TYPE data)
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

        public bool TruncateList(List<HIS_HEIN_PATIENT_TYPE> listData)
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

        public List<HIS_HEIN_PATIENT_TYPE> Get(HisHeinPatientTypeSO search, CommonParam param)
        {
            List<HIS_HEIN_PATIENT_TYPE> result = new List<HIS_HEIN_PATIENT_TYPE>();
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

        public HIS_HEIN_PATIENT_TYPE GetById(long id, HisHeinPatientTypeSO search)
        {
            HIS_HEIN_PATIENT_TYPE result = null;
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
