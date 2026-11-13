using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisProductInfo
{
    partial class HisProductInfoTruncate : EntityBase
    {
        public HisProductInfoTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_PRODUCT_INFO>();
        }

        private BridgeDAO<HIS_PRODUCT_INFO> bridgeDAO;

        public bool Truncate(HIS_PRODUCT_INFO data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_PRODUCT_INFO> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
