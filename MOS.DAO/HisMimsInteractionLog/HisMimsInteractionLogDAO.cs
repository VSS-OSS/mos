using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisMimsInteractionLog
{
    public partial class HisMimsInteractionLogDAO : EntityBase
    {
        private HisMimsInteractionLogCreate CreateWorker
        {
            get
            {
                return (HisMimsInteractionLogCreate)Worker.Get<HisMimsInteractionLogCreate>();
            }
        }
        private HisMimsInteractionLogUpdate UpdateWorker
        {
            get
            {
                return (HisMimsInteractionLogUpdate)Worker.Get<HisMimsInteractionLogUpdate>();
            }
        }
        private HisMimsInteractionLogDelete DeleteWorker
        {
            get
            {
                return (HisMimsInteractionLogDelete)Worker.Get<HisMimsInteractionLogDelete>();
            }
        }
        private HisMimsInteractionLogTruncate TruncateWorker
        {
            get
            {
                return (HisMimsInteractionLogTruncate)Worker.Get<HisMimsInteractionLogTruncate>();
            }
        }
        private HisMimsInteractionLogGet GetWorker
        {
            get
            {
                return (HisMimsInteractionLogGet)Worker.Get<HisMimsInteractionLogGet>();
            }
        }
        private HisMimsInteractionLogCheck CheckWorker
        {
            get
            {
                return (HisMimsInteractionLogCheck)Worker.Get<HisMimsInteractionLogCheck>();
            }
        }

        public bool Create(HIS_MIMS_INTERACTION_LOG data)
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

        public bool CreateList(List<HIS_MIMS_INTERACTION_LOG> listData)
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

        public bool Update(HIS_MIMS_INTERACTION_LOG data)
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

        public bool UpdateList(List<HIS_MIMS_INTERACTION_LOG> listData)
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

        public bool Delete(HIS_MIMS_INTERACTION_LOG data)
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

        public bool DeleteList(List<HIS_MIMS_INTERACTION_LOG> listData)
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

        public bool Truncate(HIS_MIMS_INTERACTION_LOG data)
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

        public bool TruncateList(List<HIS_MIMS_INTERACTION_LOG> listData)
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

        public List<HIS_MIMS_INTERACTION_LOG> Get(HisMimsInteractionLogSO search, CommonParam param)
        {
            List<HIS_MIMS_INTERACTION_LOG> result = new List<HIS_MIMS_INTERACTION_LOG>();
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

        public HIS_MIMS_INTERACTION_LOG GetById(long id, HisMimsInteractionLogSO search)
        {
            HIS_MIMS_INTERACTION_LOG result = null;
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
