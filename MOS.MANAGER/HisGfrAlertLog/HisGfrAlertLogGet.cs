using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisGfrAlertLog
{
    partial class HisGfrAlertLogGet : BusinessBase
    {
        internal HisGfrAlertLogGet()
            : base()
        {

        }

        internal HisGfrAlertLogGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_GFR_ALERT_LOG> Get(HisGfrAlertLogFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisGfrAlertLogDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_GFR_ALERT_LOG GetById(long id)
        {
            try
            {
                return GetById(id, new HisGfrAlertLogFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_GFR_ALERT_LOG GetById(long id, HisGfrAlertLogFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisGfrAlertLogDAO.GetById(id, filter.Query());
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
