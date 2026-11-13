using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisSupplyOrder
{
    partial class HisSupplyOrderUpdate : EntityBase
    {
        public HisSupplyOrderUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SUPPLY_ORDER>();
        }

        private BridgeDAO<HIS_SUPPLY_ORDER> bridgeDAO;

        public bool Update(HIS_SUPPLY_ORDER data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_SUPPLY_ORDER> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
