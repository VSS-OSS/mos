using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisServiceConsult
{
    public partial class HisServiceConsultDAO : EntityBase
    {
        public List<V_HIS_SERVICE_CONSULT> GetView(HisServiceConsultSO search, CommonParam param)
        {
            List<V_HIS_SERVICE_CONSULT> result = new List<V_HIS_SERVICE_CONSULT>();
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

        public V_HIS_SERVICE_CONSULT GetViewById(long id, HisServiceConsultSO search)
        {
            V_HIS_SERVICE_CONSULT result = null;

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
    }
}
