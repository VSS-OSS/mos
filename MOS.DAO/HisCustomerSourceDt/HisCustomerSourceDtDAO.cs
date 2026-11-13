using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisCustomerSourceDt
{
    public partial class HisCustomerSourceDtDAO : EntityBase
    {
        private HisCustomerSourceDtCreate CreateWorker
        {
            get
            {
                return (HisCustomerSourceDtCreate)Worker.Get<HisCustomerSourceDtCreate>();
            }
        }
        private HisCustomerSourceDtUpdate UpdateWorker
        {
            get
            {
                return (HisCustomerSourceDtUpdate)Worker.Get<HisCustomerSourceDtUpdate>();
            }
        }
        private HisCustomerSourceDtDelete DeleteWorker
        {
            get
            {
                return (HisCustomerSourceDtDelete)Worker.Get<HisCustomerSourceDtDelete>();
            }
        }
        private HisCustomerSourceDtTruncate TruncateWorker
        {
            get
            {
                return (HisCustomerSourceDtTruncate)Worker.Get<HisCustomerSourceDtTruncate>();
            }
        }
        private HisCustomerSourceDtGet GetWorker
        {
            get
            {
                return (HisCustomerSourceDtGet)Worker.Get<HisCustomerSourceDtGet>();
            }
        }
        private HisCustomerSourceDtCheck CheckWorker
        {
            get
            {
                return (HisCustomerSourceDtCheck)Worker.Get<HisCustomerSourceDtCheck>();
            }
        }

        public bool Create(HIS_CUSTOMER_SOURCE_DT data)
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

        public bool CreateList(List<HIS_CUSTOMER_SOURCE_DT> listData)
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

        public bool Update(HIS_CUSTOMER_SOURCE_DT data)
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

        public bool UpdateList(List<HIS_CUSTOMER_SOURCE_DT> listData)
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

        public bool Delete(HIS_CUSTOMER_SOURCE_DT data)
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

        public bool DeleteList(List<HIS_CUSTOMER_SOURCE_DT> listData)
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

        public bool Truncate(HIS_CUSTOMER_SOURCE_DT data)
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

        public bool TruncateList(List<HIS_CUSTOMER_SOURCE_DT> listData)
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

        public List<HIS_CUSTOMER_SOURCE_DT> Get(HisCustomerSourceDtSO search, CommonParam param)
        {
            List<HIS_CUSTOMER_SOURCE_DT> result = new List<HIS_CUSTOMER_SOURCE_DT>();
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

        public HIS_CUSTOMER_SOURCE_DT GetById(long id, HisCustomerSourceDtSO search)
        {
            HIS_CUSTOMER_SOURCE_DT result = null;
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
