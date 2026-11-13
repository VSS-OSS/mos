using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisBidMetyAdjust
{
    partial class HisBidMetyAdjustCheck : EntityBase
    {
        public HisBidMetyAdjustCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_BID_METY_ADJUST>();
        }

        private BridgeDAO<HIS_BID_METY_ADJUST> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
