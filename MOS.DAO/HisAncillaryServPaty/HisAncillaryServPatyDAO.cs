using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisAncillaryServPaty
{
    public partial class HisAncillaryServPatyDAO : EntityBase
    {
        private HisAncillaryServPatyCreate CreateWorker
        {
            get
            {
                return (HisAncillaryServPatyCreate)Worker.Get<HisAncillaryServPatyCreate>();
            }
        }
        private HisAncillaryServPatyUpdate UpdateWorker
        {
            get
            {
                return (HisAncillaryServPatyUpdate)Worker.Get<HisAncillaryServPatyUpdate>();
            }
        }
        private HisAncillaryServPatyDelete DeleteWorker
        {
            get
            {
                return (HisAncillaryServPatyDelete)Worker.Get<HisAncillaryServPatyDelete>();
            }
        }
        private HisAncillaryServPatyTruncate TruncateWorker
        {
            get
            {
                return (HisAncillaryServPatyTruncate)Worker.Get<HisAncillaryServPatyTruncate>();
            }
        }
        private HisAncillaryServPatyGet GetWorker
        {
            get
            {
                return (HisAncillaryServPatyGet)Worker.Get<HisAncillaryServPatyGet>();
            }
        }
        private HisAncillaryServPatyCheck CheckWorker
        {
            get
            {
                return (HisAncillaryServPatyCheck)Worker.Get<HisAncillaryServPatyCheck>();
            }
        }

        public bool Create(HIS_ANCILLARY_SERV_PATY data)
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

        public bool CreateList(List<HIS_ANCILLARY_SERV_PATY> listData)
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

        public bool Update(HIS_ANCILLARY_SERV_PATY data)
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

        public bool UpdateList(List<HIS_ANCILLARY_SERV_PATY> listData)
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

        public bool Delete(HIS_ANCILLARY_SERV_PATY data)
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

        public bool DeleteList(List<HIS_ANCILLARY_SERV_PATY> listData)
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

        public bool Truncate(HIS_ANCILLARY_SERV_PATY data)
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

        public bool TruncateList(List<HIS_ANCILLARY_SERV_PATY> listData)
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

        public List<HIS_ANCILLARY_SERV_PATY> Get(HisAncillaryServPatySO search, CommonParam param)
        {
            List<HIS_ANCILLARY_SERV_PATY> result = new List<HIS_ANCILLARY_SERV_PATY>();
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

        public HIS_ANCILLARY_SERV_PATY GetById(long id, HisAncillaryServPatySO search)
        {
            HIS_ANCILLARY_SERV_PATY result = null;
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
