using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisKskSytHcm
{
    partial class HisKskSytHcmCheck : EntityBase
    {
        public HisKskSytHcmCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_KSK_SYT_HCM>();
        }

        private BridgeDAO<HIS_KSK_SYT_HCM> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
