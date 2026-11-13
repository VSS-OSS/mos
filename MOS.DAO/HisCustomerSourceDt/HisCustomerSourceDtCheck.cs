using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisCustomerSourceDt
{
    partial class HisCustomerSourceDtCheck : EntityBase
    {
        public HisCustomerSourceDtCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_CUSTOMER_SOURCE_DT>();
        }

        private BridgeDAO<HIS_CUSTOMER_SOURCE_DT> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
