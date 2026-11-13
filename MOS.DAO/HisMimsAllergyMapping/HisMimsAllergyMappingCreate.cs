using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisMimsAllergyMapping
{
    partial class HisMimsAllergyMappingCreate : EntityBase
    {
        public HisMimsAllergyMappingCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_MIMS_ALLERGY_MAPPING>();
        }

        private BridgeDAO<HIS_MIMS_ALLERGY_MAPPING> bridgeDAO;

        public bool Create(HIS_MIMS_ALLERGY_MAPPING data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_MIMS_ALLERGY_MAPPING> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
