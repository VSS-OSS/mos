using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisSurgQuota
{
    public partial class HisSurgQuotaDAO : EntityBase
    {
        private HisSurgQuotaCreate CreateWorker
        {
            get
            {
                return (HisSurgQuotaCreate)Worker.Get<HisSurgQuotaCreate>();
            }
        }
        private HisSurgQuotaUpdate UpdateWorker
        {
            get
            {
                return (HisSurgQuotaUpdate)Worker.Get<HisSurgQuotaUpdate>();
            }
        }
        private HisSurgQuotaDelete DeleteWorker
        {
            get
            {
                return (HisSurgQuotaDelete)Worker.Get<HisSurgQuotaDelete>();
            }
        }
        private HisSurgQuotaTruncate TruncateWorker
        {
            get
            {
                return (HisSurgQuotaTruncate)Worker.Get<HisSurgQuotaTruncate>();
            }
        }
        private HisSurgQuotaGet GetWorker
        {
            get
            {
                return (HisSurgQuotaGet)Worker.Get<HisSurgQuotaGet>();
            }
        }
        private HisSurgQuotaCheck CheckWorker
        {
            get
            {
                return (HisSurgQuotaCheck)Worker.Get<HisSurgQuotaCheck>();
            }
        }

        public bool Create(HIS_SURG_QUOTA data)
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

        public bool CreateList(List<HIS_SURG_QUOTA> listData)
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

        public bool Update(HIS_SURG_QUOTA data)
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

        public bool UpdateList(List<HIS_SURG_QUOTA> listData)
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

        public bool Delete(HIS_SURG_QUOTA data)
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

        public bool DeleteList(List<HIS_SURG_QUOTA> listData)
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

        public bool Truncate(HIS_SURG_QUOTA data)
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

        public bool TruncateList(List<HIS_SURG_QUOTA> listData)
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

        public List<HIS_SURG_QUOTA> Get(HisSurgQuotaSO search, CommonParam param)
        {
            List<HIS_SURG_QUOTA> result = new List<HIS_SURG_QUOTA>();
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

        public HIS_SURG_QUOTA GetById(long id, HisSurgQuotaSO search)
        {
            HIS_SURG_QUOTA result = null;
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
