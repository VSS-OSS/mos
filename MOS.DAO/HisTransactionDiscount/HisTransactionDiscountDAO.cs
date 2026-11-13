using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisTransactionDiscount
{
    public partial class HisTransactionDiscountDAO : EntityBase
    {
        private HisTransactionDiscountCreate CreateWorker
        {
            get
            {
                return (HisTransactionDiscountCreate)Worker.Get<HisTransactionDiscountCreate>();
            }
        }
        private HisTransactionDiscountUpdate UpdateWorker
        {
            get
            {
                return (HisTransactionDiscountUpdate)Worker.Get<HisTransactionDiscountUpdate>();
            }
        }
        private HisTransactionDiscountDelete DeleteWorker
        {
            get
            {
                return (HisTransactionDiscountDelete)Worker.Get<HisTransactionDiscountDelete>();
            }
        }
        private HisTransactionDiscountTruncate TruncateWorker
        {
            get
            {
                return (HisTransactionDiscountTruncate)Worker.Get<HisTransactionDiscountTruncate>();
            }
        }
        private HisTransactionDiscountGet GetWorker
        {
            get
            {
                return (HisTransactionDiscountGet)Worker.Get<HisTransactionDiscountGet>();
            }
        }
        private HisTransactionDiscountCheck CheckWorker
        {
            get
            {
                return (HisTransactionDiscountCheck)Worker.Get<HisTransactionDiscountCheck>();
            }
        }

        public bool Create(HIS_TRANSACTION_DISCOUNT data)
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

        public bool CreateList(List<HIS_TRANSACTION_DISCOUNT> listData)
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

        public bool Update(HIS_TRANSACTION_DISCOUNT data)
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

        public bool UpdateList(List<HIS_TRANSACTION_DISCOUNT> listData)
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

        public bool Delete(HIS_TRANSACTION_DISCOUNT data)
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

        public bool DeleteList(List<HIS_TRANSACTION_DISCOUNT> listData)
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

        public bool Truncate(HIS_TRANSACTION_DISCOUNT data)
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

        public bool TruncateList(List<HIS_TRANSACTION_DISCOUNT> listData)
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

        public List<HIS_TRANSACTION_DISCOUNT> Get(HisTransactionDiscountSO search, CommonParam param)
        {
            List<HIS_TRANSACTION_DISCOUNT> result = new List<HIS_TRANSACTION_DISCOUNT>();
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

        public HIS_TRANSACTION_DISCOUNT GetById(long id, HisTransactionDiscountSO search)
        {
            HIS_TRANSACTION_DISCOUNT result = null;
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
