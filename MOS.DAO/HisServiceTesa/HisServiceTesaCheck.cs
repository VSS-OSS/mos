using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisServiceTesa
{
    partial class HisServiceTesaCheck : EntityBase
    {
        public HisServiceTesaCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SERVICE_TESA>();
        }

        private BridgeDAO<HIS_SERVICE_TESA> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
