using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisProductInfo
{
    partial class HisProductInfoCheck : EntityBase
    {
        public HisProductInfoCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_PRODUCT_INFO>();
        }

        private BridgeDAO<HIS_PRODUCT_INFO> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
