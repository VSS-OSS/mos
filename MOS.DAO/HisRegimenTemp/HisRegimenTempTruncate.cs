using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisRegimenTemp
{
    partial class HisRegimenTempTruncate : EntityBase
    {
        public HisRegimenTempTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_REGIMEN_TEMP>();
        }

        private BridgeDAO<HIS_REGIMEN_TEMP> bridgeDAO;

        public bool Truncate(HIS_REGIMEN_TEMP data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_REGIMEN_TEMP> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
