using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisKskProDriver
{
    partial class HisKskProDriverCheck : EntityBase
    {
        public HisKskProDriverCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_KSK_PRO_DRIVER>();
        }

        private BridgeDAO<HIS_KSK_PRO_DRIVER> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
