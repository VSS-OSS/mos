using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisDrugUseAnalysis
{
    partial class HisDrugUseAnalysisCreate : EntityBase
    {
        public HisDrugUseAnalysisCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_DRUG_USE_ANALYSIS>();
        }

        private BridgeDAO<HIS_DRUG_USE_ANALYSIS> bridgeDAO;

        public bool Create(HIS_DRUG_USE_ANALYSIS data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_DRUG_USE_ANALYSIS> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
