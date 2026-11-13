using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisIcdSkinPathology
{
    partial class HisIcdSkinPathologyUpdate : EntityBase
    {
        public HisIcdSkinPathologyUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_ICD_SKIN_PATHOLOGY>();
        }

        private BridgeDAO<HIS_ICD_SKIN_PATHOLOGY> bridgeDAO;

        public bool Update(HIS_ICD_SKIN_PATHOLOGY data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_ICD_SKIN_PATHOLOGY> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
