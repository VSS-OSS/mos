using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisSupplyOrderDetail
{
    partial class HisSupplyOrderDetailCheck : EntityBase
    {
        public HisSupplyOrderDetailCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SUPPLY_ORDER_DETAIL>();
        }

        private BridgeDAO<HIS_SUPPLY_ORDER_DETAIL> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
