using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisCustomerSource
{
    partial class HisCustomerSourceTruncate : EntityBase
    {
        public HisCustomerSourceTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_CUSTOMER_SOURCE>();
        }

        private BridgeDAO<HIS_CUSTOMER_SOURCE> bridgeDAO;

        public bool Truncate(HIS_CUSTOMER_SOURCE data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_CUSTOMER_SOURCE> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
