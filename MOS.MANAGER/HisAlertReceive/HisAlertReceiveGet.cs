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
        internal HisAlertReceiveGet()
            : base()
        {

        }

        internal HisAlertReceiveGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_ALERT_RECEIVE> Get(HisAlertReceiveFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisAlertReceiveDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_ALERT_RECEIVE GetById(long id)
        {
            try
            {
                return GetById(id, new HisAlertReceiveFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_ALERT_RECEIVE GetById(long id, HisAlertReceiveFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisAlertReceiveDAO.GetById(id, filter.Query());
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
