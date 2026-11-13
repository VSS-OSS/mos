using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisTransactionDiscount
{
    partial class HisTransactionDiscountUpdate : EntityBase
    {
        public HisTransactionDiscountUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_TRANSACTION_DISCOUNT>();
        }

        private BridgeDAO<HIS_TRANSACTION_DISCOUNT> bridgeDAO;

        public bool Update(HIS_TRANSACTION_DISCOUNT data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_TRANSACTION_DISCOUNT> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
