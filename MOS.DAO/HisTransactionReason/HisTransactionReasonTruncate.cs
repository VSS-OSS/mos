using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisTransactionReason
{
    partial class HisTransactionReasonTruncate : EntityBase
    {
        public HisTransactionReasonTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_TRANSACTION_REASON>();
        }

        private BridgeDAO<HIS_TRANSACTION_REASON> bridgeDAO;

        public bool Truncate(HIS_TRANSACTION_REASON data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_TRANSACTION_REASON> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
