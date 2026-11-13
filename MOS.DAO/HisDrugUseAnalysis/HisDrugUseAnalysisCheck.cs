using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisDrugUseAnalysis
{
    partial class HisDrugUseAnalysisCheck : EntityBase
    {
        public HisDrugUseAnalysisCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_DRUG_USE_ANALYSIS>();
        }

        private BridgeDAO<HIS_DRUG_USE_ANALYSIS> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
