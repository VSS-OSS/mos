using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisEcdsDiseaseCase
{
    partial class HisEcdsDiseaseCaseUpdate : EntityBase
    {
        public HisEcdsDiseaseCaseUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_ECDS_DISEASE_CASE>();
        }

        private BridgeDAO<HIS_ECDS_DISEASE_CASE> bridgeDAO;

        public bool Update(HIS_ECDS_DISEASE_CASE data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_ECDS_DISEASE_CASE> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
