using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisMimsMapping
{
    public partial class HisMimsMappingDAO : EntityBase
    {
        public List<V_HIS_MIMS_MAPPING> GetView(HisMimsMappingSO search, CommonParam param)
        {
            List<V_HIS_MIMS_MAPPING> result = new List<V_HIS_MIMS_MAPPING>();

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

        public HIS_MIMS_MAPPING GetByCode(string code, HisMimsMappingSO search)
        {
            HIS_MIMS_MAPPING result = null;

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
        
        public V_HIS_MIMS_MAPPING GetViewById(long id, HisMimsMappingSO search)
        {
            V_HIS_MIMS_MAPPING result = null;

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

        public V_HIS_MIMS_MAPPING GetViewByCode(string code, HisMimsMappingSO search)
        {
            V_HIS_MIMS_MAPPING result = null;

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

        public Dictionary<string, HIS_MIMS_MAPPING> GetDicByCode(HisMimsMappingSO search, CommonParam param)
        {
            Dictionary<string, HIS_MIMS_MAPPING> result = new Dictionary<string, HIS_MIMS_MAPPING>();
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
