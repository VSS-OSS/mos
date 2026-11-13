using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisTransactionDiscount
{
    partial class HisTransactionDiscountCheck : EntityBase
    {
        public HisTransactionDiscountCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_TRANSACTION_DISCOUNT>();
        }

        private BridgeDAO<HIS_TRANSACTION_DISCOUNT> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
