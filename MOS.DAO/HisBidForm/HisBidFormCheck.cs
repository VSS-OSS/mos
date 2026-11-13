using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisBidForm
{
    partial class HisBidFormCheck : EntityBase
    {
        public HisBidFormCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_BID_FORM>();
        }

        private BridgeDAO<HIS_BID_FORM> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
