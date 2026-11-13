using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisIcdSkinPathology
{
    partial class HisIcdSkinPathologyTruncate : EntityBase
    {
        public HisIcdSkinPathologyTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_ICD_SKIN_PATHOLOGY>();
        }

        private BridgeDAO<HIS_ICD_SKIN_PATHOLOGY> bridgeDAO;

        public bool Truncate(HIS_ICD_SKIN_PATHOLOGY data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_ICD_SKIN_PATHOLOGY> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
