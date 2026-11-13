using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisEcdsDiseaseCase
{
    partial class HisEcdsDiseaseCaseTruncate : EntityBase
    {
        public HisEcdsDiseaseCaseTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_ECDS_DISEASE_CASE>();
        }

        private BridgeDAO<HIS_ECDS_DISEASE_CASE> bridgeDAO;

        public bool Truncate(HIS_ECDS_DISEASE_CASE data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_ECDS_DISEASE_CASE> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
