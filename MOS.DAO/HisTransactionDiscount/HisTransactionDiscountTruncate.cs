using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisTransactionDiscount
{
    partial class HisTransactionDiscountTruncate : EntityBase
    {
        public HisTransactionDiscountTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_TRANSACTION_DISCOUNT>();
        }

        private BridgeDAO<HIS_TRANSACTION_DISCOUNT> bridgeDAO;

        public bool Truncate(HIS_TRANSACTION_DISCOUNT data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_TRANSACTION_DISCOUNT> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
