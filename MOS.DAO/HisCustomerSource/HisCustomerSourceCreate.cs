using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisCustomerSource
{
    partial class HisCustomerSourceCreate : EntityBase
    {
        public HisCustomerSourceCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_CUSTOMER_SOURCE>();
        }

        private BridgeDAO<HIS_CUSTOMER_SOURCE> bridgeDAO;

        public bool Create(HIS_CUSTOMER_SOURCE data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_CUSTOMER_SOURCE> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
