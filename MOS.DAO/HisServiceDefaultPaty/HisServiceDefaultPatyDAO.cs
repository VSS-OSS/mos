using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisServiceDefaultPaty
{
    public partial class HisServiceDefaultPatyDAO : EntityBase
    {
        private HisServiceDefaultPatyCreate CreateWorker
        {
            get
            {
                return (HisServiceDefaultPatyCreate)Worker.Get<HisServiceDefaultPatyCreate>();
            }
        }
        private HisServiceDefaultPatyUpdate UpdateWorker
        {
            get
            {
                return (HisServiceDefaultPatyUpdate)Worker.Get<HisServiceDefaultPatyUpdate>();
            }
        }
        private HisServiceDefaultPatyDelete DeleteWorker
        {
            get
            {
                return (HisServiceDefaultPatyDelete)Worker.Get<HisServiceDefaultPatyDelete>();
            }
        }
        private HisServiceDefaultPatyTruncate TruncateWorker
        {
            get
            {
                return (HisServiceDefaultPatyTruncate)Worker.Get<HisServiceDefaultPatyTruncate>();
            }
        }
        private HisServiceDefaultPatyGet GetWorker
        {
            get
            {
                return (HisServiceDefaultPatyGet)Worker.Get<HisServiceDefaultPatyGet>();
            }
        }
        private HisServiceDefaultPatyCheck CheckWorker
        {
            get
            {
                return (HisServiceDefaultPatyCheck)Worker.Get<HisServiceDefaultPatyCheck>();
            }
        }

        public bool Create(HIS_SERVICE_DEFAULT_PATY data)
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

        public bool CreateList(List<HIS_SERVICE_DEFAULT_PATY> listData)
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

        public bool Update(HIS_SERVICE_DEFAULT_PATY data)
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

        public bool UpdateList(List<HIS_SERVICE_DEFAULT_PATY> listData)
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

        public bool Delete(HIS_SERVICE_DEFAULT_PATY data)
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

        public bool DeleteList(List<HIS_SERVICE_DEFAULT_PATY> listData)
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

        public bool Truncate(HIS_SERVICE_DEFAULT_PATY data)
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

        public bool TruncateList(List<HIS_SERVICE_DEFAULT_PATY> listData)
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

        public List<HIS_SERVICE_DEFAULT_PATY> Get(HisServiceDefaultPatySO search, CommonParam param)
        {
            List<HIS_SERVICE_DEFAULT_PATY> result = new List<HIS_SERVICE_DEFAULT_PATY>();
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

        public HIS_SERVICE_DEFAULT_PATY GetById(long id, HisServiceDefaultPatySO search)
        {
            HIS_SERVICE_DEFAULT_PATY result = null;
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
