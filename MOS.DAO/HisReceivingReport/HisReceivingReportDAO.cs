using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisReceivingReport
{
    public partial class HisReceivingReportDAO : EntityBase
    {
        private HisReceivingReportCreate CreateWorker
        {
            get
            {
                return (HisReceivingReportCreate)Worker.Get<HisReceivingReportCreate>();
            }
        }
        private HisReceivingReportUpdate UpdateWorker
        {
            get
            {
                return (HisReceivingReportUpdate)Worker.Get<HisReceivingReportUpdate>();
            }
        }
        private HisReceivingReportDelete DeleteWorker
        {
            get
            {
                return (HisReceivingReportDelete)Worker.Get<HisReceivingReportDelete>();
            }
        }
        private HisReceivingReportTruncate TruncateWorker
        {
            get
            {
                return (HisReceivingReportTruncate)Worker.Get<HisReceivingReportTruncate>();
            }
        }
        private HisReceivingReportGet GetWorker
        {
            get
            {
                return (HisReceivingReportGet)Worker.Get<HisReceivingReportGet>();
            }
        }
        private HisReceivingReportCheck CheckWorker
        {
            get
            {
                return (HisReceivingReportCheck)Worker.Get<HisReceivingReportCheck>();
            }
        }

        public bool Create(HIS_RECEIVING_REPORT data)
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

        public bool CreateList(List<HIS_RECEIVING_REPORT> listData)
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

        public bool Update(HIS_RECEIVING_REPORT data)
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

        public bool UpdateList(List<HIS_RECEIVING_REPORT> listData)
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

        public bool Delete(HIS_RECEIVING_REPORT data)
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

        public bool DeleteList(List<HIS_RECEIVING_REPORT> listData)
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

        public bool Truncate(HIS_RECEIVING_REPORT data)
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

        public bool TruncateList(List<HIS_RECEIVING_REPORT> listData)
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

        public List<HIS_RECEIVING_REPORT> Get(HisReceivingReportSO search, CommonParam param)
        {
            List<HIS_RECEIVING_REPORT> result = new List<HIS_RECEIVING_REPORT>();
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

        public HIS_RECEIVING_REPORT GetById(long id, HisReceivingReportSO search)
        {
            HIS_RECEIVING_REPORT result = null;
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
