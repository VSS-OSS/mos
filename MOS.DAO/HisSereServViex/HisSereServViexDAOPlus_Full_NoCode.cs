using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisSereServViex
{
    public partial class HisSereServViexDAO : EntityBase
    {
        public List<V_HIS_SERE_SERV_VIEX> GetView(HisSereServViexSO search, CommonParam param)
        {
            List<V_HIS_SERE_SERV_VIEX> result = new List<V_HIS_SERE_SERV_VIEX>();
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

        public V_HIS_SERE_SERV_VIEX GetViewById(long id, HisSereServViexSO search)
        {
            V_HIS_SERE_SERV_VIEX result = null;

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
