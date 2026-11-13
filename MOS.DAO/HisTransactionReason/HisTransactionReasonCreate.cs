using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisTransactionReason
{
    partial class HisTransactionReasonCreate : EntityBase
    {
        public HisTransactionReasonCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_TRANSACTION_REASON>();
        }

        private BridgeDAO<HIS_TRANSACTION_REASON> bridgeDAO;

        public bool Create(HIS_TRANSACTION_REASON data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_TRANSACTION_REASON> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
