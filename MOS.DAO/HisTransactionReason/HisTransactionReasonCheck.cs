using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisTransactionReason
{
    partial class HisTransactionReasonCheck : EntityBase
    {
        public HisTransactionReasonCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_TRANSACTION_REASON>();
        }

        private BridgeDAO<HIS_TRANSACTION_REASON> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
