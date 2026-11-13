using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisSupplyOrderDetail
{
    partial class HisSupplyOrderDetailCreate : EntityBase
    {
        public HisSupplyOrderDetailCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SUPPLY_ORDER_DETAIL>();
        }

        private BridgeDAO<HIS_SUPPLY_ORDER_DETAIL> bridgeDAO;

        public bool Create(HIS_SUPPLY_ORDER_DETAIL data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_SUPPLY_ORDER_DETAIL> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
