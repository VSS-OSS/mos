using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisLocationNode
{
    public partial class HisLocationNodeDAO : EntityBase
    {
        public List<V_HIS_LOCATION_NODE> GetView(HisLocationNodeSO search, CommonParam param)
        {
            List<V_HIS_LOCATION_NODE> result = new List<V_HIS_LOCATION_NODE>();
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

        public V_HIS_LOCATION_NODE GetViewById(long id, HisLocationNodeSO search)
        {
            V_HIS_LOCATION_NODE result = null;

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
