using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisTransactionPayform
{
    partial class HisTransactionPayformTruncate : EntityBase
    {
        public HisTransactionPayformTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_TRANSACTION_PAYFORM>();
        }

        private BridgeDAO<HIS_TRANSACTION_PAYFORM> bridgeDAO;

        public bool Truncate(HIS_TRANSACTION_PAYFORM data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_TRANSACTION_PAYFORM> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
