using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisAlertReceive
{
    partial class HisAlertReceiveGet : BusinessBase
    {
        internal List<V_HIS_ALERT_RECEIVE> GetView(HisAlertReceiveViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisAlertReceiveDAO.GetView(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }
    }
}
