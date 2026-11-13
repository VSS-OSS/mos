using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisCareLevel
{
    public partial class HisCareLevelDAO : EntityBase
    {
        public List<V_HIS_CARE_LEVEL> GetView(HisCareLevelSO search, CommonParam param)
        {
            List<V_HIS_CARE_LEVEL> result = new List<V_HIS_CARE_LEVEL>();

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

        public HIS_CARE_LEVEL GetByCode(string code, HisCareLevelSO search)
        {
            HIS_CARE_LEVEL result = null;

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
        
        public V_HIS_CARE_LEVEL GetViewById(long id, HisCareLevelSO search)
        {
            V_HIS_CARE_LEVEL result = null;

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

        public V_HIS_CARE_LEVEL GetViewByCode(string code, HisCareLevelSO search)
        {
            V_HIS_CARE_LEVEL result = null;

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

        public Dictionary<string, HIS_CARE_LEVEL> GetDicByCode(HisCareLevelSO search, CommonParam param)
        {
            Dictionary<string, HIS_CARE_LEVEL> result = new Dictionary<string, HIS_CARE_LEVEL>();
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
