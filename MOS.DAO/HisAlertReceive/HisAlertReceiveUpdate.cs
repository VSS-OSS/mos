using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisAlertReceive
{
    partial class HisAlertReceiveUpdate : EntityBase
    {
        public HisAlertReceiveUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_ALERT_RECEIVE>();
        }

        private BridgeDAO<HIS_ALERT_RECEIVE> bridgeDAO;

        public bool Update(HIS_ALERT_RECEIVE data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_ALERT_RECEIVE> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
