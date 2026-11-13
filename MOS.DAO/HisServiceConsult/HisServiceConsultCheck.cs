using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisServiceConsult
{
    partial class HisServiceConsultCheck : EntityBase
    {
        public HisServiceConsultCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SERVICE_CONSULT>();
        }

        private BridgeDAO<HIS_SERVICE_CONSULT> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
