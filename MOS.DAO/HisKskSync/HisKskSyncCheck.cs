using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisKskSync
{
    partial class HisKskSyncCheck : EntityBase
    {
        public HisKskSyncCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_KSK_SYNC>();
        }

        private BridgeDAO<HIS_KSK_SYNC> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
