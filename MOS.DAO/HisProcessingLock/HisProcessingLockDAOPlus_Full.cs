using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisProcessingLock
{
    public partial class HisProcessingLockDAO : EntityBase
    {
        public List<V_HIS_PROCESSING_LOCK> GetView(HisProcessingLockSO search, CommonParam param)
        {
            List<V_HIS_PROCESSING_LOCK> result = new List<V_HIS_PROCESSING_LOCK>();

            try
            {
                result = GetWorker.GetView(search, param);
            }
            catch (Exception ex)
            {
                param.HasException = true;
                Inventec.Common.Logging.LogSystem.Error(ex);
                result.Clear();
            }

            return result;
        }

        public HIS_PROCESSING_LOCK GetByCode(string code, HisProcessingLockSO search)
        {
            HIS_PROCESSING_LOCK result = null;

            try
            {
                result = GetWorker.GetByCode(code, search);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }

            return result;
        }
        
        public V_HIS_PROCESSING_LOCK GetViewById(long id, HisProcessingLockSO search)
        {
            V_HIS_PROCESSING_LOCK result = null;

            try
            {
                result = GetWorker.GetViewById(id, search);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }

            return result;
        }

        public V_HIS_PROCESSING_LOCK GetViewByCode(string code, HisProcessingLockSO search)
        {
            V_HIS_PROCESSING_LOCK result = null;

            try
            {
                result = GetWorker.GetViewByCode(code, search);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }
            return result;
        }

        public Dictionary<string, HIS_PROCESSING_LOCK> GetDicByCode(HisProcessingLockSO search, CommonParam param)
        {
            Dictionary<string, HIS_PROCESSING_LOCK> result = new Dictionary<string, HIS_PROCESSING_LOCK>();
            try
            {
                result = GetWorker.GetDicByCode(search, param);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result.Clear();
            }

            return result;
        }

        public bool ExistsCode(string code, long? id)
        {
            try
            {
                return CheckWorker.ExistsCode(code, id);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                throw;
            }
        }
    }
}
