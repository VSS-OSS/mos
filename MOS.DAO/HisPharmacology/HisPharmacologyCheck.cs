using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisPharmacology
{
    partial class HisPharmacologyCheck : EntityBase
    {
        public HisPharmacologyCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_PHARMACOLOGY>();
        }

        private BridgeDAO<HIS_PHARMACOLOGY> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
