using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisCustomerSourceDt
{
    partial class HisCustomerSourceDtTruncate : EntityBase
    {
        public HisCustomerSourceDtTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_CUSTOMER_SOURCE_DT>();
        }

        private BridgeDAO<HIS_CUSTOMER_SOURCE_DT> bridgeDAO;

        public bool Truncate(HIS_CUSTOMER_SOURCE_DT data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_CUSTOMER_SOURCE_DT> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
