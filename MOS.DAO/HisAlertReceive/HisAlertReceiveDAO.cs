using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisAlertReceive
{
    public partial class HisAlertReceiveDAO : EntityBase
    {
        private HisAlertReceiveCreate CreateWorker
        {
            get
            {
                return (HisAlertReceiveCreate)Worker.Get<HisAlertReceiveCreate>();
            }
        }
        private HisAlertReceiveUpdate UpdateWorker
        {
            get
            {
                return (HisAlertReceiveUpdate)Worker.Get<HisAlertReceiveUpdate>();
            }
        }
        private HisAlertReceiveDelete DeleteWorker
        {
            get
            {
                return (HisAlertReceiveDelete)Worker.Get<HisAlertReceiveDelete>();
            }
        }
        private HisAlertReceiveTruncate TruncateWorker
        {
            get
            {
                return (HisAlertReceiveTruncate)Worker.Get<HisAlertReceiveTruncate>();
            }
        }
        private HisAlertReceiveGet GetWorker
        {
            get
            {
                return (HisAlertReceiveGet)Worker.Get<HisAlertReceiveGet>();
            }
        }
        private HisAlertReceiveCheck CheckWorker
        {
            get
            {
                return (HisAlertReceiveCheck)Worker.Get<HisAlertReceiveCheck>();
            }
        }

        public bool Create(HIS_ALERT_RECEIVE data)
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

        public bool CreateList(List<HIS_ALERT_RECEIVE> listData)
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

        public bool Update(HIS_ALERT_RECEIVE data)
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

        public bool UpdateList(List<HIS_ALERT_RECEIVE> listData)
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

        public bool Delete(HIS_ALERT_RECEIVE data)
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

        public bool DeleteList(List<HIS_ALERT_RECEIVE> listData)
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

        public bool Truncate(HIS_ALERT_RECEIVE data)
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

        public bool TruncateList(List<HIS_ALERT_RECEIVE> listData)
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

        public List<HIS_ALERT_RECEIVE> Get(HisAlertReceiveSO search, CommonParam param)
        {
            List<HIS_ALERT_RECEIVE> result = new List<HIS_ALERT_RECEIVE>();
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

        public HIS_ALERT_RECEIVE GetById(long id, HisAlertReceiveSO search)
        {
            HIS_ALERT_RECEIVE result = null;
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
