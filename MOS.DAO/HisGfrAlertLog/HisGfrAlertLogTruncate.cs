using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisGfrAlertLog
{
    partial class HisGfrAlertLogTruncate : EntityBase
    {
        public HisGfrAlertLogTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_GFR_ALERT_LOG>();
        }

        private BridgeDAO<HIS_GFR_ALERT_LOG> bridgeDAO;

        public bool Truncate(HIS_GFR_ALERT_LOG data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_GFR_ALERT_LOG> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
