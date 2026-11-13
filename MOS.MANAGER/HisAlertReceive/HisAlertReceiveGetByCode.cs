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
        internal HIS_ALERT_RECEIVE GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisAlertReceiveFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_ALERT_RECEIVE GetByCode(string code, HisAlertReceiveFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisAlertReceiveDAO.GetByCode(code, filter.Query());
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
