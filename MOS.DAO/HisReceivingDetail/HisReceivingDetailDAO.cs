using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisReceivingDetail
{
    public partial class HisReceivingDetailDAO : EntityBase
    {
        private HisReceivingDetailCreate CreateWorker
        {
            get
            {
                return (HisReceivingDetailCreate)Worker.Get<HisReceivingDetailCreate>();
            }
        }
        private HisReceivingDetailUpdate UpdateWorker
        {
            get
            {
                return (HisReceivingDetailUpdate)Worker.Get<HisReceivingDetailUpdate>();
            }
        }
        private HisReceivingDetailDelete DeleteWorker
        {
            get
            {
                return (HisReceivingDetailDelete)Worker.Get<HisReceivingDetailDelete>();
            }
        }
        private HisReceivingDetailTruncate TruncateWorker
        {
            get
            {
                return (HisReceivingDetailTruncate)Worker.Get<HisReceivingDetailTruncate>();
            }
        }
        private HisReceivingDetailGet GetWorker
        {
            get
            {
                return (HisReceivingDetailGet)Worker.Get<HisReceivingDetailGet>();
            }
        }
        private HisReceivingDetailCheck CheckWorker
        {
            get
            {
                return (HisReceivingDetailCheck)Worker.Get<HisReceivingDetailCheck>();
            }
        }

        public bool Create(HIS_RECEIVING_DETAIL data)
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

        public bool CreateList(List<HIS_RECEIVING_DETAIL> listData)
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

        public bool Update(HIS_RECEIVING_DETAIL data)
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

        public bool UpdateList(List<HIS_RECEIVING_DETAIL> listData)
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

        public bool Delete(HIS_RECEIVING_DETAIL data)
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

        public bool DeleteList(List<HIS_RECEIVING_DETAIL> listData)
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

        public bool Truncate(HIS_RECEIVING_DETAIL data)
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

        public bool TruncateList(List<HIS_RECEIVING_DETAIL> listData)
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

        public List<HIS_RECEIVING_DETAIL> Get(HisReceivingDetailSO search, CommonParam param)
        {
            List<HIS_RECEIVING_DETAIL> result = new List<HIS_RECEIVING_DETAIL>();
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

        public HIS_RECEIVING_DETAIL GetById(long id, HisReceivingDetailSO search)
        {
            HIS_RECEIVING_DETAIL result = null;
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
