using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisReceivingReport
{
    public partial class HisReceivingReportDAO : EntityBase
    {
        public List<V_HIS_RECEIVING_REPORT> GetView(HisReceivingReportSO search, CommonParam param)
        {
            List<V_HIS_RECEIVING_REPORT> result = new List<V_HIS_RECEIVING_REPORT>();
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

        public V_HIS_RECEIVING_REPORT GetViewById(long id, HisReceivingReportSO search)
        {
            V_HIS_RECEIVING_REPORT result = null;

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
