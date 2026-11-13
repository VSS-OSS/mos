using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisInteractionReason
{
    partial class HisInteractionReasonCheck : EntityBase
    {
        public HisInteractionReasonCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_INTERACTION_REASON>();
        }

        private BridgeDAO<HIS_INTERACTION_REASON> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
