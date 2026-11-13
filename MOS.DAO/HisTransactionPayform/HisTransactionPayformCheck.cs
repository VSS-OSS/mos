using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisTransactionPayform
{
    partial class HisTransactionPayformCheck : EntityBase
    {
        public HisTransactionPayformCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_TRANSACTION_PAYFORM>();
        }

        private BridgeDAO<HIS_TRANSACTION_PAYFORM> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
