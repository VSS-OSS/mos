using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisSupplyOrder
{
    partial class HisSupplyOrderTruncate : EntityBase
    {
        public HisSupplyOrderTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SUPPLY_ORDER>();
        }

        private BridgeDAO<HIS_SUPPLY_ORDER> bridgeDAO;

        public bool Truncate(HIS_SUPPLY_ORDER data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_SUPPLY_ORDER> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
