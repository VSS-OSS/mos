using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisMimsAllergyMapping
{
    partial class HisMimsAllergyMappingCheck : EntityBase
    {
        public HisMimsAllergyMappingCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_MIMS_ALLERGY_MAPPING>();
        }

        private BridgeDAO<HIS_MIMS_ALLERGY_MAPPING> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
