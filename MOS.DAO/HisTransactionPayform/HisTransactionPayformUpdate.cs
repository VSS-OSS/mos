using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisTransactionPayform
{
    partial class HisTransactionPayformUpdate : EntityBase
    {
        public HisTransactionPayformUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_TRANSACTION_PAYFORM>();
        }

        private BridgeDAO<HIS_TRANSACTION_PAYFORM> bridgeDAO;

        public bool Update(HIS_TRANSACTION_PAYFORM data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_TRANSACTION_PAYFORM> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
