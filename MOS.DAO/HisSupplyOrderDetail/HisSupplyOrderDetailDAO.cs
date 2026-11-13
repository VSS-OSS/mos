using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisSupplyOrderDetail
{
    public partial class HisSupplyOrderDetailDAO : EntityBase
    {
        private HisSupplyOrderDetailCreate CreateWorker
        {
            get
            {
                return (HisSupplyOrderDetailCreate)Worker.Get<HisSupplyOrderDetailCreate>();
            }
        }
        private HisSupplyOrderDetailUpdate UpdateWorker
        {
            get
            {
                return (HisSupplyOrderDetailUpdate)Worker.Get<HisSupplyOrderDetailUpdate>();
            }
        }
        private HisSupplyOrderDetailDelete DeleteWorker
        {
            get
            {
                return (HisSupplyOrderDetailDelete)Worker.Get<HisSupplyOrderDetailDelete>();
            }
        }
        private HisSupplyOrderDetailTruncate TruncateWorker
        {
            get
            {
                return (HisSupplyOrderDetailTruncate)Worker.Get<HisSupplyOrderDetailTruncate>();
            }
        }
        private HisSupplyOrderDetailGet GetWorker
        {
            get
            {
                return (HisSupplyOrderDetailGet)Worker.Get<HisSupplyOrderDetailGet>();
            }
        }
        private HisSupplyOrderDetailCheck CheckWorker
        {
            get
            {
                return (HisSupplyOrderDetailCheck)Worker.Get<HisSupplyOrderDetailCheck>();
            }
        }

        public bool Create(HIS_SUPPLY_ORDER_DETAIL data)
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

        public bool CreateList(List<HIS_SUPPLY_ORDER_DETAIL> listData)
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

        public bool Update(HIS_SUPPLY_ORDER_DETAIL data)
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

        public bool UpdateList(List<HIS_SUPPLY_ORDER_DETAIL> listData)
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

        public bool Delete(HIS_SUPPLY_ORDER_DETAIL data)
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

        public bool DeleteList(List<HIS_SUPPLY_ORDER_DETAIL> listData)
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

        public bool Truncate(HIS_SUPPLY_ORDER_DETAIL data)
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

        public bool TruncateList(List<HIS_SUPPLY_ORDER_DETAIL> listData)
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

        public List<HIS_SUPPLY_ORDER_DETAIL> Get(HisSupplyOrderDetailSO search, CommonParam param)
        {
            List<HIS_SUPPLY_ORDER_DETAIL> result = new List<HIS_SUPPLY_ORDER_DETAIL>();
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

        public HIS_SUPPLY_ORDER_DETAIL GetById(long id, HisSupplyOrderDetailSO search)
        {
            HIS_SUPPLY_ORDER_DETAIL result = null;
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
