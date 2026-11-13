using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisStockDataError
{
    partial class HisStockDataErrorCreate : EntityBase
    {
        public HisStockDataErrorCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_STOCK_DATA_ERROR>();
        }

        private BridgeDAO<HIS_STOCK_DATA_ERROR> bridgeDAO;

        public bool Create(HIS_STOCK_DATA_ERROR data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_STOCK_DATA_ERROR> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
