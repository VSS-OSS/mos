using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisOverdoseReason
{
    public partial class HisOverdoseReasonDAO : EntityBase
    {
        private HisOverdoseReasonCreate CreateWorker
        {
            get
            {
                return (HisOverdoseReasonCreate)Worker.Get<HisOverdoseReasonCreate>();
            }
        }
        private HisOverdoseReasonUpdate UpdateWorker
        {
            get
            {
                return (HisOverdoseReasonUpdate)Worker.Get<HisOverdoseReasonUpdate>();
            }
        }
        private HisOverdoseReasonDelete DeleteWorker
        {
            get
            {
                return (HisOverdoseReasonDelete)Worker.Get<HisOverdoseReasonDelete>();
            }
        }
        private HisOverdoseReasonTruncate TruncateWorker
        {
            get
            {
                return (HisOverdoseReasonTruncate)Worker.Get<HisOverdoseReasonTruncate>();
            }
        }
        private HisOverdoseReasonGet GetWorker
        {
            get
            {
                return (HisOverdoseReasonGet)Worker.Get<HisOverdoseReasonGet>();
            }
        }
        private HisOverdoseReasonCheck CheckWorker
        {
            get
            {
                return (HisOverdoseReasonCheck)Worker.Get<HisOverdoseReasonCheck>();
            }
        }

        public bool Create(HIS_OVERDOSE_REASON data)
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

        public bool CreateList(List<HIS_OVERDOSE_REASON> listData)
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

        public bool Update(HIS_OVERDOSE_REASON data)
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

        public bool UpdateList(List<HIS_OVERDOSE_REASON> listData)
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

        public bool Delete(HIS_OVERDOSE_REASON data)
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

        public bool DeleteList(List<HIS_OVERDOSE_REASON> listData)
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

        public bool Truncate(HIS_OVERDOSE_REASON data)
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

        public bool TruncateList(List<HIS_OVERDOSE_REASON> listData)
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

        public List<HIS_OVERDOSE_REASON> Get(HisOverdoseReasonSO search, CommonParam param)
        {
            List<HIS_OVERDOSE_REASON> result = new List<HIS_OVERDOSE_REASON>();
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

        public HIS_OVERDOSE_REASON GetById(long id, HisOverdoseReasonSO search)
        {
            HIS_OVERDOSE_REASON result = null;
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
