using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisInteractionReason
{
    partial class HisInteractionReasonUpdate : EntityBase
    {
        public HisInteractionReasonUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_INTERACTION_REASON>();
        }

        private BridgeDAO<HIS_INTERACTION_REASON> bridgeDAO;

        public bool Update(HIS_INTERACTION_REASON data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_INTERACTION_REASON> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
