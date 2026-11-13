using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisAlertReceive
{
    partial class HisAlertReceiveCreate : EntityBase
    {
        public HisAlertReceiveCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_ALERT_RECEIVE>();
        }

        private BridgeDAO<HIS_ALERT_RECEIVE> bridgeDAO;

        public bool Create(HIS_ALERT_RECEIVE data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_ALERT_RECEIVE> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
