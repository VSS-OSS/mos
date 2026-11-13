using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisConsultPackage
{
    public partial class HisConsultPackageDAO : EntityBase
    {
        private HisConsultPackageCreate CreateWorker
        {
            get
            {
                return (HisConsultPackageCreate)Worker.Get<HisConsultPackageCreate>();
            }
        }
        private HisConsultPackageUpdate UpdateWorker
        {
            get
            {
                return (HisConsultPackageUpdate)Worker.Get<HisConsultPackageUpdate>();
            }
        }
        private HisConsultPackageDelete DeleteWorker
        {
            get
            {
                return (HisConsultPackageDelete)Worker.Get<HisConsultPackageDelete>();
            }
        }
        private HisConsultPackageTruncate TruncateWorker
        {
            get
            {
                return (HisConsultPackageTruncate)Worker.Get<HisConsultPackageTruncate>();
            }
        }
        private HisConsultPackageGet GetWorker
        {
            get
            {
                return (HisConsultPackageGet)Worker.Get<HisConsultPackageGet>();
            }
        }
        private HisConsultPackageCheck CheckWorker
        {
            get
            {
                return (HisConsultPackageCheck)Worker.Get<HisConsultPackageCheck>();
            }
        }

        public bool Create(HIS_CONSULT_PACKAGE data)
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

        public bool CreateList(List<HIS_CONSULT_PACKAGE> listData)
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

        public bool Update(HIS_CONSULT_PACKAGE data)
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

        public bool UpdateList(List<HIS_CONSULT_PACKAGE> listData)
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

        public bool Delete(HIS_CONSULT_PACKAGE data)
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

        public bool DeleteList(List<HIS_CONSULT_PACKAGE> listData)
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

        public bool Truncate(HIS_CONSULT_PACKAGE data)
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

        public bool TruncateList(List<HIS_CONSULT_PACKAGE> listData)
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

        public List<HIS_CONSULT_PACKAGE> Get(HisConsultPackageSO search, CommonParam param)
        {
            List<HIS_CONSULT_PACKAGE> result = new List<HIS_CONSULT_PACKAGE>();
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

        public HIS_CONSULT_PACKAGE GetById(long id, HisConsultPackageSO search)
        {
            HIS_CONSULT_PACKAGE result = null;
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
