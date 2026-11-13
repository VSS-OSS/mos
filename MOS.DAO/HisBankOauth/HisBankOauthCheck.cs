using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisBankOauth
{
    partial class HisBankOauthCheck : EntityBase
    {
        public HisBankOauthCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_BANK_OAUTH>();
        }

        private BridgeDAO<HIS_BANK_OAUTH> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
