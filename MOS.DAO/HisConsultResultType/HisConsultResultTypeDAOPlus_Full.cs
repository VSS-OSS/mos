using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisConsultResultType
{
    public partial class HisConsultResultTypeDAO : EntityBase
    {
        public List<V_HIS_CONSULT_RESULT_TYPE> GetView(HisConsultResultTypeSO search, CommonParam param)
        {
            List<V_HIS_CONSULT_RESULT_TYPE> result = new List<V_HIS_CONSULT_RESULT_TYPE>();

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

        public HIS_CONSULT_RESULT_TYPE GetByCode(string code, HisConsultResultTypeSO search)
        {
            HIS_CONSULT_RESULT_TYPE result = null;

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
        
        public V_HIS_CONSULT_RESULT_TYPE GetViewById(long id, HisConsultResultTypeSO search)
        {
            V_HIS_CONSULT_RESULT_TYPE result = null;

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

        public V_HIS_CONSULT_RESULT_TYPE GetViewByCode(string code, HisConsultResultTypeSO search)
        {
            V_HIS_CONSULT_RESULT_TYPE result = null;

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

        public Dictionary<string, HIS_CONSULT_RESULT_TYPE> GetDicByCode(HisConsultResultTypeSO search, CommonParam param)
        {
            Dictionary<string, HIS_CONSULT_RESULT_TYPE> result = new Dictionary<string, HIS_CONSULT_RESULT_TYPE>();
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
