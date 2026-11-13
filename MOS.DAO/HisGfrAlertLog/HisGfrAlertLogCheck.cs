using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisGfrAlertLog
{
    partial class HisGfrAlertLogCheck : EntityBase
    {
        public HisGfrAlertLogCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_GFR_ALERT_LOG>();
        }

        private BridgeDAO<HIS_GFR_ALERT_LOG> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
