using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisReceivingDetail
{
    public partial class HisReceivingDetailDAO : EntityBase
    {
        public List<V_HIS_RECEIVING_DETAIL> GetView(HisReceivingDetailSO search, CommonParam param)
        {
            List<V_HIS_RECEIVING_DETAIL> result = new List<V_HIS_RECEIVING_DETAIL>();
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

        public V_HIS_RECEIVING_DETAIL GetViewById(long id, HisReceivingDetailSO search)
        {
            V_HIS_RECEIVING_DETAIL result = null;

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
