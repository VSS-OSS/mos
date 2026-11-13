using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisBidMatyAdjust
{
    partial class HisBidMatyAdjustCheck : EntityBase
    {
        public HisBidMatyAdjustCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_BID_MATY_ADJUST>();
        }

        private BridgeDAO<HIS_BID_MATY_ADJUST> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
