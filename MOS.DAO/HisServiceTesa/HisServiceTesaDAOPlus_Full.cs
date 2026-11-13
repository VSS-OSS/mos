using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisServiceTesa
{
    public partial class HisServiceTesaDAO : EntityBase
    {
        public List<V_HIS_SERVICE_TESA> GetView(HisServiceTesaSO search, CommonParam param)
        {
            List<V_HIS_SERVICE_TESA> result = new List<V_HIS_SERVICE_TESA>();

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

        public HIS_SERVICE_TESA GetByCode(string code, HisServiceTesaSO search)
        {
            HIS_SERVICE_TESA result = null;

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
        
        public V_HIS_SERVICE_TESA GetViewById(long id, HisServiceTesaSO search)
        {
            V_HIS_SERVICE_TESA result = null;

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

        public V_HIS_SERVICE_TESA GetViewByCode(string code, HisServiceTesaSO search)
        {
            V_HIS_SERVICE_TESA result = null;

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

        public Dictionary<string, HIS_SERVICE_TESA> GetDicByCode(HisServiceTesaSO search, CommonParam param)
        {
            Dictionary<string, HIS_SERVICE_TESA> result = new Dictionary<string, HIS_SERVICE_TESA>();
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
