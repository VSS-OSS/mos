using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisSupportRequest
{
    partial class HisSupportRequestCheck : EntityBase
    {
        public HisSupportRequestCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SUPPORT_REQUEST>();
        }

        private BridgeDAO<HIS_SUPPORT_REQUEST> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
