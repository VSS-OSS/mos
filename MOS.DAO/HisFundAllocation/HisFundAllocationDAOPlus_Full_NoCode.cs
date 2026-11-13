using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisFundAllocation
{
    public partial class HisFundAllocationDAO : EntityBase
    {
        public List<V_HIS_FUND_ALLOCATION> GetView(HisFundAllocationSO search, CommonParam param)
        {
            List<V_HIS_FUND_ALLOCATION> result = new List<V_HIS_FUND_ALLOCATION>();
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

        public V_HIS_FUND_ALLOCATION GetViewById(long id, HisFundAllocationSO search)
        {
            V_HIS_FUND_ALLOCATION result = null;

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
