using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisServiceExclusive
{
    partial class HisServiceExclusiveCheck : EntityBase
    {
        public HisServiceExclusiveCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SERVICE_EXCLUSIVE>();
        }

        private BridgeDAO<HIS_SERVICE_EXCLUSIVE> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
