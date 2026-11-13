using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisOverdoseReason
{
    public partial class HisOverdoseReasonDAO : EntityBase
    {
        public List<V_HIS_OVERDOSE_REASON> GetView(HisOverdoseReasonSO search, CommonParam param)
        {
            List<V_HIS_OVERDOSE_REASON> result = new List<V_HIS_OVERDOSE_REASON>();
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

        public V_HIS_OVERDOSE_REASON GetViewById(long id, HisOverdoseReasonSO search)
        {
            V_HIS_OVERDOSE_REASON result = null;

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
