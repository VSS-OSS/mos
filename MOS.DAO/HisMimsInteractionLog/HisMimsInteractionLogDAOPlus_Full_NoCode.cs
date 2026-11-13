using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisMimsInteractionLog
{
    public partial class HisMimsInteractionLogDAO : EntityBase
    {
        public List<V_HIS_MIMS_INTERACTION_LOG> GetView(HisMimsInteractionLogSO search, CommonParam param)
        {
            List<V_HIS_MIMS_INTERACTION_LOG> result = new List<V_HIS_MIMS_INTERACTION_LOG>();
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

        public V_HIS_MIMS_INTERACTION_LOG GetViewById(long id, HisMimsInteractionLogSO search)
        {
            V_HIS_MIMS_INTERACTION_LOG result = null;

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
