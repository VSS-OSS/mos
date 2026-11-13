using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisCareLevel
{
    partial class HisCareLevelTruncate : EntityBase
    {
        public HisCareLevelTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_CARE_LEVEL>();
        }

        private BridgeDAO<HIS_CARE_LEVEL> bridgeDAO;

        public bool Truncate(HIS_CARE_LEVEL data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_CARE_LEVEL> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
