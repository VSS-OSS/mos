using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisDrugUseAnalysis
{
    partial class HisDrugUseAnalysisTruncate : EntityBase
    {
        public HisDrugUseAnalysisTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_DRUG_USE_ANALYSIS>();
        }

        private BridgeDAO<HIS_DRUG_USE_ANALYSIS> bridgeDAO;

        public bool Truncate(HIS_DRUG_USE_ANALYSIS data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_DRUG_USE_ANALYSIS> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
