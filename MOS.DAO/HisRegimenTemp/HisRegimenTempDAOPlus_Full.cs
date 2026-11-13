using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisRegimenTemp
{
    public partial class HisRegimenTempDAO : EntityBase
    {
        public List<V_HIS_REGIMEN_TEMP> GetView(HisRegimenTempSO search, CommonParam param)
        {
            List<V_HIS_REGIMEN_TEMP> result = new List<V_HIS_REGIMEN_TEMP>();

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

        public HIS_REGIMEN_TEMP GetByCode(string code, HisRegimenTempSO search)
        {
            HIS_REGIMEN_TEMP result = null;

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
        
        public V_HIS_REGIMEN_TEMP GetViewById(long id, HisRegimenTempSO search)
        {
            V_HIS_REGIMEN_TEMP result = null;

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

        public V_HIS_REGIMEN_TEMP GetViewByCode(string code, HisRegimenTempSO search)
        {
            V_HIS_REGIMEN_TEMP result = null;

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

        public Dictionary<string, HIS_REGIMEN_TEMP> GetDicByCode(HisRegimenTempSO search, CommonParam param)
        {
            Dictionary<string, HIS_REGIMEN_TEMP> result = new Dictionary<string, HIS_REGIMEN_TEMP>();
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
