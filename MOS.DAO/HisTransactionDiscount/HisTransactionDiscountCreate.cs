using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisTransactionDiscount
{
    partial class HisTransactionDiscountCreate : EntityBase
    {
        public HisTransactionDiscountCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_TRANSACTION_DISCOUNT>();
        }

        private BridgeDAO<HIS_TRANSACTION_DISCOUNT> bridgeDAO;

        public bool Create(HIS_TRANSACTION_DISCOUNT data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_TRANSACTION_DISCOUNT> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
