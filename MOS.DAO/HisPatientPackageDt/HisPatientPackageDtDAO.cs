using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisPatientPackageDt
{
    public partial class HisPatientPackageDtDAO : EntityBase
    {
        private HisPatientPackageDtCreate CreateWorker
        {
            get
            {
                return (HisPatientPackageDtCreate)Worker.Get<HisPatientPackageDtCreate>();
            }
        }
        private HisPatientPackageDtUpdate UpdateWorker
        {
            get
            {
                return (HisPatientPackageDtUpdate)Worker.Get<HisPatientPackageDtUpdate>();
            }
        }
        private HisPatientPackageDtDelete DeleteWorker
        {
            get
            {
                return (HisPatientPackageDtDelete)Worker.Get<HisPatientPackageDtDelete>();
            }
        }
        private HisPatientPackageDtTruncate TruncateWorker
        {
            get
            {
                return (HisPatientPackageDtTruncate)Worker.Get<HisPatientPackageDtTruncate>();
            }
        }
        private HisPatientPackageDtGet GetWorker
        {
            get
            {
                return (HisPatientPackageDtGet)Worker.Get<HisPatientPackageDtGet>();
            }
        }
        private HisPatientPackageDtCheck CheckWorker
        {
            get
            {
                return (HisPatientPackageDtCheck)Worker.Get<HisPatientPackageDtCheck>();
            }
        }

        public bool Create(HIS_PATIENT_PACKAGE_DT data)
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

        public bool CreateList(List<HIS_PATIENT_PACKAGE_DT> listData)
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

        public bool Update(HIS_PATIENT_PACKAGE_DT data)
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

        public bool UpdateList(List<HIS_PATIENT_PACKAGE_DT> listData)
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

        public bool Delete(HIS_PATIENT_PACKAGE_DT data)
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

        public bool DeleteList(List<HIS_PATIENT_PACKAGE_DT> listData)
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

        public bool Truncate(HIS_PATIENT_PACKAGE_DT data)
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

        public bool TruncateList(List<HIS_PATIENT_PACKAGE_DT> listData)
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

        public List<HIS_PATIENT_PACKAGE_DT> Get(HisPatientPackageDtSO search, CommonParam param)
        {
            List<HIS_PATIENT_PACKAGE_DT> result = new List<HIS_PATIENT_PACKAGE_DT>();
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

        public HIS_PATIENT_PACKAGE_DT GetById(long id, HisPatientPackageDtSO search)
        {
            HIS_PATIENT_PACKAGE_DT result = null;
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
