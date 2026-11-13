using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisGfrAlertLog
{
    partial class HisGfrAlertLogCreate : EntityBase
    {
        public HisGfrAlertLogCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_GFR_ALERT_LOG>();
        }

        private BridgeDAO<HIS_GFR_ALERT_LOG> bridgeDAO;

        public bool Create(HIS_GFR_ALERT_LOG data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_GFR_ALERT_LOG> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
