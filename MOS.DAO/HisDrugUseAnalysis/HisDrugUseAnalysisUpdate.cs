using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisDrugUseAnalysis
{
    partial class HisDrugUseAnalysisUpdate : EntityBase
    {
        public HisDrugUseAnalysisUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_DRUG_USE_ANALYSIS>();
        }

        private BridgeDAO<HIS_DRUG_USE_ANALYSIS> bridgeDAO;

        public bool Update(HIS_DRUG_USE_ANALYSIS data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_DRUG_USE_ANALYSIS> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
