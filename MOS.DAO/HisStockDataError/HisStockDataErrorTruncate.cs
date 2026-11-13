using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisStockDataError
{
    partial class HisStockDataErrorTruncate : EntityBase
    {
        public HisStockDataErrorTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_STOCK_DATA_ERROR>();
        }

        private BridgeDAO<HIS_STOCK_DATA_ERROR> bridgeDAO;

        public bool Truncate(HIS_STOCK_DATA_ERROR data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_STOCK_DATA_ERROR> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
