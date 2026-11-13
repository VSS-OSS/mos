using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisKskSytHcmM2
{
    partial class HisKskSytHcmM2Check : EntityBase
    {
        public HisKskSytHcmM2Check()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_KSK_SYT_HCM_M2>();
        }

        private BridgeDAO<HIS_KSK_SYT_HCM_M2> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
