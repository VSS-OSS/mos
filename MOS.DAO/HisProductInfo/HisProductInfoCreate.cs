using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisProductInfo
{
    partial class HisProductInfoCreate : EntityBase
    {
        public HisProductInfoCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_PRODUCT_INFO>();
        }

        private BridgeDAO<HIS_PRODUCT_INFO> bridgeDAO;

        public bool Create(HIS_PRODUCT_INFO data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_PRODUCT_INFO> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
