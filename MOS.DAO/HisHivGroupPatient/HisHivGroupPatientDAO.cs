using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisHivGroupPatient
{
    public partial class HisHivGroupPatientDAO : EntityBase
    {
        private HisHivGroupPatientCreate CreateWorker
        {
            get
            {
                return (HisHivGroupPatientCreate)Worker.Get<HisHivGroupPatientCreate>();
            }
        }
        private HisHivGroupPatientUpdate UpdateWorker
        {
            get
            {
                return (HisHivGroupPatientUpdate)Worker.Get<HisHivGroupPatientUpdate>();
            }
        }
        private HisHivGroupPatientDelete DeleteWorker
        {
            get
            {
                return (HisHivGroupPatientDelete)Worker.Get<HisHivGroupPatientDelete>();
            }
        }
        private HisHivGroupPatientTruncate TruncateWorker
        {
            get
            {
                return (HisHivGroupPatientTruncate)Worker.Get<HisHivGroupPatientTruncate>();
            }
        }
        private HisHivGroupPatientGet GetWorker
        {
            get
            {
                return (HisHivGroupPatientGet)Worker.Get<HisHivGroupPatientGet>();
            }
        }
        private HisHivGroupPatientCheck CheckWorker
        {
            get
            {
                return (HisHivGroupPatientCheck)Worker.Get<HisHivGroupPatientCheck>();
            }
        }

        public bool Create(HIS_HIV_GROUP_PATIENT data)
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

        public bool CreateList(List<HIS_HIV_GROUP_PATIENT> listData)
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

        public bool Update(HIS_HIV_GROUP_PATIENT data)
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

        public bool UpdateList(List<HIS_HIV_GROUP_PATIENT> listData)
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

        public bool Delete(HIS_HIV_GROUP_PATIENT data)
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

        public bool DeleteList(List<HIS_HIV_GROUP_PATIENT> listData)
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

        public bool Truncate(HIS_HIV_GROUP_PATIENT data)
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

        public bool TruncateList(List<HIS_HIV_GROUP_PATIENT> listData)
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

        public List<HIS_HIV_GROUP_PATIENT> Get(HisHivGroupPatientSO search, CommonParam param)
        {
            List<HIS_HIV_GROUP_PATIENT> result = new List<HIS_HIV_GROUP_PATIENT>();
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

        public HIS_HIV_GROUP_PATIENT GetById(long id, HisHivGroupPatientSO search)
        {
            HIS_HIV_GROUP_PATIENT result = null;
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
