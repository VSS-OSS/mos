using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisAlertReceive
{
    partial class HisAlertReceiveTruncate : EntityBase
    {
        public HisAlertReceiveTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_ALERT_RECEIVE>();
        }

        private BridgeDAO<HIS_ALERT_RECEIVE> bridgeDAO;

        public bool Truncate(HIS_ALERT_RECEIVE data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_ALERT_RECEIVE> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
