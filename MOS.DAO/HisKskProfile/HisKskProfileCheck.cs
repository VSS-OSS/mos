using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisKskProfile
{
    partial class HisKskProfileCheck : EntityBase
    {
        public HisKskProfileCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_KSK_PROFILE>();
        }

        private BridgeDAO<HIS_KSK_PROFILE> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
