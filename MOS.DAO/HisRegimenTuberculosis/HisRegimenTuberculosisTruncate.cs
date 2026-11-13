using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisRegimenTuberculosis
{
    partial class HisRegimenTuberculosisTruncate : EntityBase
    {
        public HisRegimenTuberculosisTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_REGIMEN_TUBERCULOSIS>();
        }

        private BridgeDAO<HIS_REGIMEN_TUBERCULOSIS> bridgeDAO;

        public bool Truncate(HIS_REGIMEN_TUBERCULOSIS data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_REGIMEN_TUBERCULOSIS> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
