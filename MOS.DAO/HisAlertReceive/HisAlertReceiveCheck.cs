using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisAlertReceive
{
    partial class HisAlertReceiveCheck : EntityBase
    {
        public HisAlertReceiveCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_ALERT_RECEIVE>();
        }

        private BridgeDAO<HIS_ALERT_RECEIVE> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
