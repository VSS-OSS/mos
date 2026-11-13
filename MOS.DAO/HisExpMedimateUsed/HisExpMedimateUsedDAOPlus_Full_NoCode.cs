using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisExpMedimateUsed
{
    public partial class HisExpMedimateUsedDAO : EntityBase
    {
        public List<V_HIS_EXP_MEDIMATE_USED> GetView(HisExpMedimateUsedSO search, CommonParam param)
        {
            List<V_HIS_EXP_MEDIMATE_USED> result = new List<V_HIS_EXP_MEDIMATE_USED>();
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

        public V_HIS_EXP_MEDIMATE_USED GetViewById(long id, HisExpMedimateUsedSO search)
        {
            V_HIS_EXP_MEDIMATE_USED result = null;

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
