using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisCustomerSource
{
    partial class HisCustomerSourceCheck : EntityBase
    {
        public HisCustomerSourceCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_CUSTOMER_SOURCE>();
        }

        private BridgeDAO<HIS_CUSTOMER_SOURCE> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
