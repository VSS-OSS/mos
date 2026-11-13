using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisSupplyOrder
{
    partial class HisSupplyOrderCreate : EntityBase
    {
        public HisSupplyOrderCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SUPPLY_ORDER>();
        }

        private BridgeDAO<HIS_SUPPLY_ORDER> bridgeDAO;

        public bool Create(HIS_SUPPLY_ORDER data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_SUPPLY_ORDER> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
