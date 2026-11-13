using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisInteractionReason
{
    partial class HisInteractionReasonTruncate : EntityBase
    {
        public HisInteractionReasonTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_INTERACTION_REASON>();
        }

        private BridgeDAO<HIS_INTERACTION_REASON> bridgeDAO;

        public bool Truncate(HIS_INTERACTION_REASON data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_INTERACTION_REASON> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
