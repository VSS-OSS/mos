using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisSupplyOrderDetail
{
    partial class HisSupplyOrderDetailTruncate : EntityBase
    {
        public HisSupplyOrderDetailTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SUPPLY_ORDER_DETAIL>();
        }

        private BridgeDAO<HIS_SUPPLY_ORDER_DETAIL> bridgeDAO;

        public bool Truncate(HIS_SUPPLY_ORDER_DETAIL data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_SUPPLY_ORDER_DETAIL> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
