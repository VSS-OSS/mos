using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisServiceDefaultPaty
{
    public partial class HisServiceDefaultPatyDAO : EntityBase
    {
        public List<V_HIS_SERVICE_DEFAULT_PATY> GetView(HisServiceDefaultPatySO search, CommonParam param)
        {
            List<V_HIS_SERVICE_DEFAULT_PATY> result = new List<V_HIS_SERVICE_DEFAULT_PATY>();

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

        public HIS_SERVICE_DEFAULT_PATY GetByCode(string code, HisServiceDefaultPatySO search)
        {
            HIS_SERVICE_DEFAULT_PATY result = null;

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
        
        public V_HIS_SERVICE_DEFAULT_PATY GetViewById(long id, HisServiceDefaultPatySO search)
        {
            V_HIS_SERVICE_DEFAULT_PATY result = null;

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

        public V_HIS_SERVICE_DEFAULT_PATY GetViewByCode(string code, HisServiceDefaultPatySO search)
        {
            V_HIS_SERVICE_DEFAULT_PATY result = null;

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

        public Dictionary<string, HIS_SERVICE_DEFAULT_PATY> GetDicByCode(HisServiceDefaultPatySO search, CommonParam param)
        {
            Dictionary<string, HIS_SERVICE_DEFAULT_PATY> result = new Dictionary<string, HIS_SERVICE_DEFAULT_PATY>();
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
