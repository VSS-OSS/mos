using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisFundAllocation
{
    partial class HisFundAllocationCheck : EntityBase
    {
        public HisFundAllocationCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_FUND_ALLOCATION>();
        }

        private BridgeDAO<HIS_FUND_ALLOCATION> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
