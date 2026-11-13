using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisMimsInteractionLog
{
    partial class HisMimsInteractionLogCheck : EntityBase
    {
        public HisMimsInteractionLogCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_MIMS_INTERACTION_LOG>();
        }

        private BridgeDAO<HIS_MIMS_INTERACTION_LOG> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
