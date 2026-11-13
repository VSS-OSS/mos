using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisFundAllocationDt
{
    partial class HisFundAllocationDtCheck : EntityBase
    {
        public HisFundAllocationDtCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_FUND_ALLOCATION_DT>();
        }

        private BridgeDAO<HIS_FUND_ALLOCATION_DT> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
