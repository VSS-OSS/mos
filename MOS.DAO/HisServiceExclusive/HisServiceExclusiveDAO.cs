using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisServiceExclusive
{
    public partial class HisServiceExclusiveDAO : EntityBase
    {
        private HisServiceExclusiveCreate CreateWorker
        {
            get
            {
                return (HisServiceExclusiveCreate)Worker.Get<HisServiceExclusiveCreate>();
            }
        }
        private HisServiceExclusiveUpdate UpdateWorker
        {
            get
            {
                return (HisServiceExclusiveUpdate)Worker.Get<HisServiceExclusiveUpdate>();
            }
        }
        private HisServiceExclusiveDelete DeleteWorker
        {
            get
            {
                return (HisServiceExclusiveDelete)Worker.Get<HisServiceExclusiveDelete>();
            }
        }
        private HisServiceExclusiveTruncate TruncateWorker
        {
            get
            {
                return (HisServiceExclusiveTruncate)Worker.Get<HisServiceExclusiveTruncate>();
            }
        }
        private HisServiceExclusiveGet GetWorker
        {
            get
            {
                return (HisServiceExclusiveGet)Worker.Get<HisServiceExclusiveGet>();
            }
        }
        private HisServiceExclusiveCheck CheckWorker
        {
            get
            {
                return (HisServiceExclusiveCheck)Worker.Get<HisServiceExclusiveCheck>();
            }
        }

        public bool Create(HIS_SERVICE_EXCLUSIVE data)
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

        public bool CreateList(List<HIS_SERVICE_EXCLUSIVE> listData)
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

        public bool Update(HIS_SERVICE_EXCLUSIVE data)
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

        public bool UpdateList(List<HIS_SERVICE_EXCLUSIVE> listData)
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

        public bool Delete(HIS_SERVICE_EXCLUSIVE data)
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

        public bool DeleteList(List<HIS_SERVICE_EXCLUSIVE> listData)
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

        public bool Truncate(HIS_SERVICE_EXCLUSIVE data)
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

        public bool TruncateList(List<HIS_SERVICE_EXCLUSIVE> listData)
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

        public List<HIS_SERVICE_EXCLUSIVE> Get(HisServiceExclusiveSO search, CommonParam param)
        {
            List<HIS_SERVICE_EXCLUSIVE> result = new List<HIS_SERVICE_EXCLUSIVE>();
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

        public HIS_SERVICE_EXCLUSIVE GetById(long id, HisServiceExclusiveSO search)
        {
            HIS_SERVICE_EXCLUSIVE result = null;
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
