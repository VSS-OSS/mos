using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisServiceDefaultPaty
{
    partial class HisServiceDefaultPatyCheck : EntityBase
    {
        public HisServiceDefaultPatyCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SERVICE_DEFAULT_PATY>();
        }

        private BridgeDAO<HIS_SERVICE_DEFAULT_PATY> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
