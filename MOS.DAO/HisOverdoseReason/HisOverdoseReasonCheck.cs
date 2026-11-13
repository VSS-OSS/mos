using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisOverdoseReason
{
    partial class HisOverdoseReasonCheck : EntityBase
    {
        public HisOverdoseReasonCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_OVERDOSE_REASON>();
        }

        private BridgeDAO<HIS_OVERDOSE_REASON> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
