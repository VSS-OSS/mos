using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisAlertReceive
{
    public partial class HisAlertReceiveDAO : EntityBase
    {
        public List<V_HIS_ALERT_RECEIVE> GetView(HisAlertReceiveSO search, CommonParam param)
        {
            List<V_HIS_ALERT_RECEIVE> result = new List<V_HIS_ALERT_RECEIVE>();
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

        public V_HIS_ALERT_RECEIVE GetViewById(long id, HisAlertReceiveSO search)
        {
            V_HIS_ALERT_RECEIVE result = null;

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
