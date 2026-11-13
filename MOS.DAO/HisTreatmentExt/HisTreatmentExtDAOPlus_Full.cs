using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisTreatmentExt
{
    public partial class HisTreatmentExtDAO : EntityBase
    {
        public List<V_HIS_TREATMENT_EXT> GetView(HisTreatmentExtSO search, CommonParam param)
        {
            List<V_HIS_TREATMENT_EXT> result = new List<V_HIS_TREATMENT_EXT>();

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

        public HIS_TREATMENT_EXT GetByCode(string code, HisTreatmentExtSO search)
        {
            HIS_TREATMENT_EXT result = null;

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
        
        public V_HIS_TREATMENT_EXT GetViewById(long id, HisTreatmentExtSO search)
        {
            V_HIS_TREATMENT_EXT result = null;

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

        public V_HIS_TREATMENT_EXT GetViewByCode(string code, HisTreatmentExtSO search)
        {
            V_HIS_TREATMENT_EXT result = null;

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

        public Dictionary<string, HIS_TREATMENT_EXT> GetDicByCode(HisTreatmentExtSO search, CommonParam param)
        {
            Dictionary<string, HIS_TREATMENT_EXT> result = new Dictionary<string, HIS_TREATMENT_EXT>();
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
