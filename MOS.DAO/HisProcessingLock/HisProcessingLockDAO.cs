using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisProcessingLock
{
    public partial class HisProcessingLockDAO : EntityBase
    {
        private HisProcessingLockCreate CreateWorker
        {
            get
            {
                return (HisProcessingLockCreate)Worker.Get<HisProcessingLockCreate>();
            }
        }
        private HisProcessingLockUpdate UpdateWorker
        {
            get
            {
                return (HisProcessingLockUpdate)Worker.Get<HisProcessingLockUpdate>();
            }
        }
        private HisProcessingLockDelete DeleteWorker
        {
            get
            {
                return (HisProcessingLockDelete)Worker.Get<HisProcessingLockDelete>();
            }
        }
        private HisProcessingLockTruncate TruncateWorker
        {
            get
            {
                return (HisProcessingLockTruncate)Worker.Get<HisProcessingLockTruncate>();
            }
        }
        private HisProcessingLockGet GetWorker
        {
            get
            {
                return (HisProcessingLockGet)Worker.Get<HisProcessingLockGet>();
            }
        }
        private HisProcessingLockCheck CheckWorker
        {
            get
            {
                return (HisProcessingLockCheck)Worker.Get<HisProcessingLockCheck>();
            }
        }

        public bool Create(HIS_PROCESSING_LOCK data)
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

        public bool CreateList(List<HIS_PROCESSING_LOCK> listData)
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

        public bool Update(HIS_PROCESSING_LOCK data)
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

        public bool UpdateList(List<HIS_PROCESSING_LOCK> listData)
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

        public bool Delete(HIS_PROCESSING_LOCK data)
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

        public bool DeleteList(List<HIS_PROCESSING_LOCK> listData)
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

        public bool Truncate(HIS_PROCESSING_LOCK data)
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

        public bool TruncateList(List<HIS_PROCESSING_LOCK> listData)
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

        public List<HIS_PROCESSING_LOCK> Get(HisProcessingLockSO search, CommonParam param)
        {
            List<HIS_PROCESSING_LOCK> result = new List<HIS_PROCESSING_LOCK>();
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

        public HIS_PROCESSING_LOCK GetById(long id, HisProcessingLockSO search)
        {
            HIS_PROCESSING_LOCK result = null;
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
