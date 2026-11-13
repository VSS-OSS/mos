using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisGfrAlertLog
{
    partial class HisGfrAlertLogUpdate : EntityBase
    {
        public HisGfrAlertLogUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_GFR_ALERT_LOG>();
        }

        private BridgeDAO<HIS_GFR_ALERT_LOG> bridgeDAO;

        public bool Update(HIS_GFR_ALERT_LOG data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_GFR_ALERT_LOG> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
