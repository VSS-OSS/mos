using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisMimsAllergyMapping
{
    partial class HisMimsAllergyMappingUpdate : EntityBase
    {
        public HisMimsAllergyMappingUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_MIMS_ALLERGY_MAPPING>();
        }

        private BridgeDAO<HIS_MIMS_ALLERGY_MAPPING> bridgeDAO;

        public bool Update(HIS_MIMS_ALLERGY_MAPPING data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_MIMS_ALLERGY_MAPPING> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
