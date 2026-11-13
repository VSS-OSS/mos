using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisKskUnderSix
{
    partial class HisKskUnderSixCheck : EntityBase
    {
        public HisKskUnderSixCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_KSK_UNDER_SIX>();
        }

        private BridgeDAO<HIS_KSK_UNDER_SIX> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
