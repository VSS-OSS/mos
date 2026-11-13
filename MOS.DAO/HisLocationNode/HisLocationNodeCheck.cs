using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisLocationNode
{
    partial class HisLocationNodeCheck : EntityBase
    {
        public HisLocationNodeCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_LOCATION_NODE>();
        }

        private BridgeDAO<HIS_LOCATION_NODE> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
