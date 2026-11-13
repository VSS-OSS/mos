using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisStockDataError
{
    partial class HisStockDataErrorUpdate : EntityBase
    {
        public HisStockDataErrorUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_STOCK_DATA_ERROR>();
        }

        private BridgeDAO<HIS_STOCK_DATA_ERROR> bridgeDAO;

        public bool Update(HIS_STOCK_DATA_ERROR data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_STOCK_DATA_ERROR> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
