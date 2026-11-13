using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisTransactionReason
{
    partial class HisTransactionReasonUpdate : EntityBase
    {
        public HisTransactionReasonUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_TRANSACTION_REASON>();
        }

        private BridgeDAO<HIS_TRANSACTION_REASON> bridgeDAO;

        public bool Update(HIS_TRANSACTION_REASON data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_TRANSACTION_REASON> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
