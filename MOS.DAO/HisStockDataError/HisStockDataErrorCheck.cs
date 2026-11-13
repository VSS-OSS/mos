using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisStockDataError
{
    partial class HisStockDataErrorCheck : EntityBase
    {
        public HisStockDataErrorCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_STOCK_DATA_ERROR>();
        }

        private BridgeDAO<HIS_STOCK_DATA_ERROR> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
