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
        internal V_HIS_ALERT_RECEIVE GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisAlertReceiveViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_ALERT_RECEIVE GetViewByCode(string code, HisAlertReceiveViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisAlertReceiveDAO.GetViewByCode(code, filter.Query());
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
