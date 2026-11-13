using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisOverdoseReason
{
    partial class HisOverdoseReasonUpdate : EntityBase
    {
        public HisOverdoseReasonUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_OVERDOSE_REASON>();
        }

        private BridgeDAO<HIS_OVERDOSE_REASON> bridgeDAO;

        public bool Update(HIS_OVERDOSE_REASON data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_OVERDOSE_REASON> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
