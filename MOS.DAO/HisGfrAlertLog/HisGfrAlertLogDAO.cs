using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisGfrAlertLog
{
    public partial class HisGfrAlertLogDAO : EntityBase
    {
        private HisGfrAlertLogCreate CreateWorker
        {
            get
            {
                return (HisGfrAlertLogCreate)Worker.Get<HisGfrAlertLogCreate>();
            }
        }
        private HisGfrAlertLogUpdate UpdateWorker
        {
            get
            {
                return (HisGfrAlertLogUpdate)Worker.Get<HisGfrAlertLogUpdate>();
            }
        }
        private HisGfrAlertLogDelete DeleteWorker
        {
            get
            {
                return (HisGfrAlertLogDelete)Worker.Get<HisGfrAlertLogDelete>();
            }
        }
        private HisGfrAlertLogTruncate TruncateWorker
        {
            get
            {
                return (HisGfrAlertLogTruncate)Worker.Get<HisGfrAlertLogTruncate>();
            }
        }
        private HisGfrAlertLogGet GetWorker
        {
            get
            {
                return (HisGfrAlertLogGet)Worker.Get<HisGfrAlertLogGet>();
            }
        }
        private HisGfrAlertLogCheck CheckWorker
        {
            get
            {
                return (HisGfrAlertLogCheck)Worker.Get<HisGfrAlertLogCheck>();
            }
        }

        public bool Create(HIS_GFR_ALERT_LOG data)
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

        public bool CreateList(List<HIS_GFR_ALERT_LOG> listData)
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

        public bool Update(HIS_GFR_ALERT_LOG data)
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

        public bool UpdateList(List<HIS_GFR_ALERT_LOG> listData)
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

        public bool Delete(HIS_GFR_ALERT_LOG data)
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

        public bool DeleteList(List<HIS_GFR_ALERT_LOG> listData)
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

        public bool Truncate(HIS_GFR_ALERT_LOG data)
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

        public bool TruncateList(List<HIS_GFR_ALERT_LOG> listData)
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

        public List<HIS_GFR_ALERT_LOG> Get(HisGfrAlertLogSO search, CommonParam param)
        {
            List<HIS_GFR_ALERT_LOG> result = new List<HIS_GFR_ALERT_LOG>();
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

        public HIS_GFR_ALERT_LOG GetById(long id, HisGfrAlertLogSO search)
        {
            HIS_GFR_ALERT_LOG result = null;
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
