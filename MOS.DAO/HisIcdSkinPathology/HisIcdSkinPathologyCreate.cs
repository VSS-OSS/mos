using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisIcdSkinPathology
{
    partial class HisIcdSkinPathologyCreate : EntityBase
    {
        public HisIcdSkinPathologyCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_ICD_SKIN_PATHOLOGY>();
        }

        private BridgeDAO<HIS_ICD_SKIN_PATHOLOGY> bridgeDAO;

        public bool Create(HIS_ICD_SKIN_PATHOLOGY data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_ICD_SKIN_PATHOLOGY> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
