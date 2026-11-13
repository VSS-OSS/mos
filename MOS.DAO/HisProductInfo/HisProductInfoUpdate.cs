using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisProductInfo
{
    partial class HisProductInfoUpdate : EntityBase
    {
        public HisProductInfoUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_PRODUCT_INFO>();
        }

        private BridgeDAO<HIS_PRODUCT_INFO> bridgeDAO;

        public bool Update(HIS_PRODUCT_INFO data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_PRODUCT_INFO> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
