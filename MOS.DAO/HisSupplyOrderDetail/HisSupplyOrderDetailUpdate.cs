using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisSupplyOrderDetail
{
    partial class HisSupplyOrderDetailUpdate : EntityBase
    {
        public HisSupplyOrderDetailUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SUPPLY_ORDER_DETAIL>();
        }

        private BridgeDAO<HIS_SUPPLY_ORDER_DETAIL> bridgeDAO;

        public bool Update(HIS_SUPPLY_ORDER_DETAIL data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_SUPPLY_ORDER_DETAIL> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
