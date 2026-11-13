using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisTransactionPayform
{
    public partial class HisTransactionPayformDAO : EntityBase
    {
        private HisTransactionPayformCreate CreateWorker
        {
            get
            {
                return (HisTransactionPayformCreate)Worker.Get<HisTransactionPayformCreate>();
            }
        }
        private HisTransactionPayformUpdate UpdateWorker
        {
            get
            {
                return (HisTransactionPayformUpdate)Worker.Get<HisTransactionPayformUpdate>();
            }
        }
        private HisTransactionPayformDelete DeleteWorker
        {
            get
            {
                return (HisTransactionPayformDelete)Worker.Get<HisTransactionPayformDelete>();
            }
        }
        private HisTransactionPayformTruncate TruncateWorker
        {
            get
            {
                return (HisTransactionPayformTruncate)Worker.Get<HisTransactionPayformTruncate>();
            }
        }
        private HisTransactionPayformGet GetWorker
        {
            get
            {
                return (HisTransactionPayformGet)Worker.Get<HisTransactionPayformGet>();
            }
        }
        private HisTransactionPayformCheck CheckWorker
        {
            get
            {
                return (HisTransactionPayformCheck)Worker.Get<HisTransactionPayformCheck>();
            }
        }

        public bool Create(HIS_TRANSACTION_PAYFORM data)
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

        public bool CreateList(List<HIS_TRANSACTION_PAYFORM> listData)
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

        public bool Update(HIS_TRANSACTION_PAYFORM data)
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

        public bool UpdateList(List<HIS_TRANSACTION_PAYFORM> listData)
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

        public bool Delete(HIS_TRANSACTION_PAYFORM data)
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

        public bool DeleteList(List<HIS_TRANSACTION_PAYFORM> listData)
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

        public bool Truncate(HIS_TRANSACTION_PAYFORM data)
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

        public bool TruncateList(List<HIS_TRANSACTION_PAYFORM> listData)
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

        public List<HIS_TRANSACTION_PAYFORM> Get(HisTransactionPayformSO search, CommonParam param)
        {
            List<HIS_TRANSACTION_PAYFORM> result = new List<HIS_TRANSACTION_PAYFORM>();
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

        public HIS_TRANSACTION_PAYFORM GetById(long id, HisTransactionPayformSO search)
        {
            HIS_TRANSACTION_PAYFORM result = null;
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
