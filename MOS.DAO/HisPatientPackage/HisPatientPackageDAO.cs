using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisPatientPackage
{
    public partial class HisPatientPackageDAO : EntityBase
    {
        private HisPatientPackageCreate CreateWorker
        {
            get
            {
                return (HisPatientPackageCreate)Worker.Get<HisPatientPackageCreate>();
            }
        }
        private HisPatientPackageUpdate UpdateWorker
        {
            get
            {
                return (HisPatientPackageUpdate)Worker.Get<HisPatientPackageUpdate>();
            }
        }
        private HisPatientPackageDelete DeleteWorker
        {
            get
            {
                return (HisPatientPackageDelete)Worker.Get<HisPatientPackageDelete>();
            }
        }
        private HisPatientPackageTruncate TruncateWorker
        {
            get
            {
                return (HisPatientPackageTruncate)Worker.Get<HisPatientPackageTruncate>();
            }
        }
        private HisPatientPackageGet GetWorker
        {
            get
            {
                return (HisPatientPackageGet)Worker.Get<HisPatientPackageGet>();
            }
        }
        private HisPatientPackageCheck CheckWorker
        {
            get
            {
                return (HisPatientPackageCheck)Worker.Get<HisPatientPackageCheck>();
            }
        }

        public bool Create(HIS_PATIENT_PACKAGE data)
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

        public bool CreateList(List<HIS_PATIENT_PACKAGE> listData)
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

        public bool Update(HIS_PATIENT_PACKAGE data)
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

        public bool UpdateList(List<HIS_PATIENT_PACKAGE> listData)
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

        public bool Delete(HIS_PATIENT_PACKAGE data)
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

        public bool DeleteList(List<HIS_PATIENT_PACKAGE> listData)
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

        public bool Truncate(HIS_PATIENT_PACKAGE data)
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

        public bool TruncateList(List<HIS_PATIENT_PACKAGE> listData)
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

        public List<HIS_PATIENT_PACKAGE> Get(HisPatientPackageSO search, CommonParam param)
        {
            List<HIS_PATIENT_PACKAGE> result = new List<HIS_PATIENT_PACKAGE>();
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

        public HIS_PATIENT_PACKAGE GetById(long id, HisPatientPackageSO search)
        {
            HIS_PATIENT_PACKAGE result = null;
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
