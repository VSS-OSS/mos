using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisSupportRequestCmt
{
    partial class HisSupportRequestCmtCheck : EntityBase
    {
        public HisSupportRequestCmtCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SUPPORT_REQUEST_CMT>();
        }

        private BridgeDAO<HIS_SUPPORT_REQUEST_CMT> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
