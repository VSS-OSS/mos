using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisSupplyOrder
{
    partial class HisSupplyOrderCheck : EntityBase
    {
        public HisSupplyOrderCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SUPPLY_ORDER>();
        }

        private BridgeDAO<HIS_SUPPLY_ORDER> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
