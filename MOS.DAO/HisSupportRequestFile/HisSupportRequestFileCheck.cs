using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisSupportRequestFile
{
    partial class HisSupportRequestFileCheck : EntityBase
    {
        public HisSupportRequestFileCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SUPPORT_REQUEST_FILE>();
        }

        private BridgeDAO<HIS_SUPPORT_REQUEST_FILE> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
