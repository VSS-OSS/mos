using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisAncillaryServPaty
{
    partial class HisAncillaryServPatyCheck : EntityBase
    {
        public HisAncillaryServPatyCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_ANCILLARY_SERV_PATY>();
        }

        private BridgeDAO<HIS_ANCILLARY_SERV_PATY> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
