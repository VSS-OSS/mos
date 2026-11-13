using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisOverdoseReason
{
    partial class HisOverdoseReasonTruncate : EntityBase
    {
        public HisOverdoseReasonTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_OVERDOSE_REASON>();
        }

        private BridgeDAO<HIS_OVERDOSE_REASON> bridgeDAO;

        public bool Truncate(HIS_OVERDOSE_REASON data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_OVERDOSE_REASON> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
